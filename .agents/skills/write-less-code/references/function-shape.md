# Function Shape Reference

> **Purpose:** Shape, refactor, and document functions for low cognitive complexity and high readability.
> **Use when:** Writing or refactoring complex business logic, when complexity passes 15 or nesting passes 3 levels, or when a function needs 3 or more arguments.
> **Applies to:** TypeScript, JavaScript, Python, Go, Rust. Tooling: Biome, SonarQube, ESLint.
> **Does not cover:** Module layout and import graphs (see [module-boundaries.md](module-boundaries.md)), network topology, or database server settings.

---

## 1. Directives

1. **Cognitive complexity ceiling.** Keep each function at 15 or lower. Nested conditionals or several branching loops are decomposed into private helpers.
2. **Early return guard clauses.** Check preconditions and handle errors at the top with immediate returns. Do not wrap the main path in deep `if`/`else` blocks.
3. **Pure functions and immutable parameters.** Treat inputs as read only. Never reassign a parameter or mutate outside state. Return new copies.
4. **Command query separation.** A function either changes state (command) or computes and returns a value (query), never both.

Pure functions with guard clauses beat nested conditionals because complexity stays flat. Clever one-liners that hide branches are rejected. Shared APIs get a JSDoc contract before the implementation.

## 2. Limits

| Measure | Limit |
| :--- | :--- |
| Cognitive complexity | 15 or lower |
| Nesting | 2 levels at most. Past 3, decompose |
| Positional parameters | 2 at most. With 3 or more, use one typed options object |
| Parameter reassignment or hidden mutation | None |

## 3. Steps

| Step | Action | Done when |
| :--- | :--- | :--- |
| Precondition guarding | Turn nested validation into flat early returns at the entry | The happy path is at the lowest indentation |
| Parameter normalization | Bundle 3 or more parameters into a typed options object | 1 or 2 parameters remain |
| Pure extraction | Move nested sub-loops into pure helpers | Complexity measures 15 or lower |

## 4. Before and after

```typescript
// BEFORE: High cognitive complexity (Score: 22), deep nesting, parameter mutation
function processTransactionsBad(
  orders: any[],
  filterStatus: string,
  applyDiscount: boolean,
) {
  let result = [];
  if (orders && orders.length > 0) {
    for (let i = 0; i < orders.length; i++) {
      if (orders[i].status === filterStatus) {
        if (orders[i].amount > 0) {
          if (applyDiscount) {
            orders[i].amount = orders[i].amount * 0.9; // MUTATION!
          }
          result.push(orders[i]);
        }
      }
    }
  }
  return result;
}

// AFTER: Cognitive complexity (Score: 3), pure, early returns, immutable
export interface ProcessOrderOptions {
  readonly status: string;
  readonly applyDiscount: boolean;
}

export interface OrderRecord {
  readonly id: string;
  readonly status: string;
  readonly amount: number;
}

/**
 * Filters and transforms orders immutably based on processing criteria.
 *
 * @param orders - The list of candidate order records.
 * @param options - Filtering and discount parameters.
 * @returns A fresh list of processed orders.
 */
export function processOrders(
  orders: readonly OrderRecord[],
  options: ProcessOrderOptions,
): OrderRecord[] {
  if (!orders || orders.length === 0) {
    return [];
  }

  return orders
    .filter((order) => order.status === options.status && order.amount > 0)
    .map((order) => transformOrder(order, options.applyDiscount));
}

function transformOrder(
  order: OrderRecord,
  applyDiscount: boolean,
): OrderRecord {
  if (!applyDiscount) {
    return order;
  }
  return {
    ...order,
    amount: order.amount * 0.9,
  };
}
```

## 5. Gate

- [ ] Cognitive complexity verified at 15 or lower.
- [ ] Guard clauses remove deep nesting (2 levels at most).
- [ ] Functions with 3 or more arguments take an options object.
- [ ] Inputs are treated as immutable, with zero parameter mutations.
- [ ] JSDoc documents parameters, return values, and expected exceptions.
