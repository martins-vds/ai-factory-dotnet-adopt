# Surviving mutants: AFA-401

Written by `afs-mutation` on its last run (base `all`): score 0.989, threshold 0.8, killed 87, survived 1. Each line is a mutant no test killed: add a test that fails on it, or simplify the code if it is equivalent. The diff under each line is the change mutmut made.

- `src/BookCatalog.Functions/BookMutations.cs:7 String mutation 83`: probably equivalent: an exception's message, which no response carries

  ```diff
  + ""
  ```

