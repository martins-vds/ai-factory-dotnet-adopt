# Surviving mutants: ABW-304

Written by `afs-mutation` on its last run (base `all`): score 0.967, threshold 0.8, killed 88, survived 3. Each line is a mutant no test killed: add a test that fails on it, or simplify the code if it is equivalent. The diff under each line is the change mutmut made.

- `src/BookCatalog.Functions/BookMutations.cs:7 String mutation 83`

  ```diff
  + ""
  ```

- `src/BookCatalog.Functions/BooksCreateFunctions.cs:43 Equality mutation 163`

  ```diff
  + bindingErrors.Count >= 0
  ```

- `src/BookCatalog.Functions/BooksEditDeleteFunctions.cs:44 Equality mutation 187`

  ```diff
  + bindingErrors.Count >= 0
  ```

