# Module Boundaries Reference

> **Purpose:** Flat dependency graphs, clear entry points, and cycle-free boundaries.
> **Use when:** Creating files or folder hierarchies, a circular dependency warning appears, or a published library needs exports.
> **Applies to:** TypeScript, Turbopack, Vite, esbuild, Webpack, madge, ESLint import plugins.
> **Does not cover:** Domain entity logic, UI presentation, or SQL queries.

---

## 1. Directives

1. **No barrel files in application code.** Do not create an `index.ts` that only re-exports siblings (`export * from './button'`). Barrels force bundlers to load unneeded graphs, slow hot reload, and cause accidental cycles.
2. **Direct imports.** Import from the defining file: `import { Button } from '@/components/button/button'`, never `import { Button } from '@/components'`.
3. **No circular dependencies.** Modules form a directed acyclic graph. If A imports B, B does not import A. Break a cycle by moving the shared contract down into a leaf module.
4. **Type-only imports.** Use `import type` for interfaces and type aliases. They are erased at compile time and add no bundle weight. This also separates the type graph from the runtime graph.
5. **Path mapping.** Configure an alias such as `@/` rooted in the source root instead of chains like `../../../../components`.

Explicit deep imports beat barrel re-exports in application code because tree shaking works and cycles stay visible.

## 2. Steps

| Step | Action | Done when |
| :--- | :--- | :--- |
| Import inspection | Replace barrel imports with direct file paths | No import points at an application `index.ts` |
| Cycle detection | Run `npx madge --circular src/` | No cycle reported |
| Type import isolation | Convert imports used only as types to `import type` | No unused module import stays in emitted chunks |

## 3. Published libraries

```json
// package.json (Published Library Package Export Pattern)
{
  "name": "@sauron/ui-core",
  "version": "1.0.0",
  "type": "module",
  "sideEffects": false,
  "exports": {
    "./button": {
      "types": "./dist/button/button.d.ts",
      "import": "./dist/button/button.js"
    },
    "./modal": {
      "types": "./dist/modal/modal.d.ts",
      "import": "./dist/modal/modal.js"
    }
  }
}
```

## 4. Application imports

```typescript
// PASS: Direct source import with explicit path alias
import { calculateDiscount } from "@/modules/billing/calculator";

// PASS: Explicit type-only import to eliminate runtime overhead
import type { InvoiceItem } from "@/modules/billing/types";

// FAIL: Barrel import that loads entire billing graph into memory
// import { calculateDiscount } from "@/modules/billing";
```

## 5. Gate

- [ ] No barrel `index.ts` created in application source folders.
- [ ] Modules import from specific feature files.
- [ ] Type-only references use `import type`.
- [ ] A check confirms zero cycles (`madge --circular`).
- [ ] Library manifests declare `"sideEffects": false`.
- [ ] Targets: zero cycles, published libraries fully tree shakeable, hot reload under a second.
