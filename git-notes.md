# Git notes

## Task 15 — Basic git

### Commands

```
git init -b main
git add .
git commit -m "chore: project skeleton and menu"
git checkout -b level-1
git checkout -b feature/git-basics
git commit -am "docs: task 15 - edit readme in feature branch"
git checkout level-1
git commit -am "docs: task 15 - edit readme in level-1"
git merge feature/git-basics   # CONFLICT в README.md
# убрал маркеры <<<<<<< ======= >>>>>>>
git add README.md
git commit -m "merge: task 15 - resolve README conflict"
git checkout main
git merge --no-ff level-1
git log --graph --oneline --all
```

### Output (git log --graph --oneline --all)

```
*   cb6c7d4 merge: level-1 into main
|\  
| *   6fde187 merge: task 15 - resolve README conflict
| |\  
| | * 484232a docs: task 15 - edit readme in feature branch
| * | 0ec9b6a docs: task 15 - edit readme in level-1
| |/  
| * f456fe6 feat: task 15 - git basics task
| * 4f3d7ca feat: task 14 - age calculation
| * 7741f47 feat: task 13 - word counter
| * d6804dc feat: task 12 - palindrome
| * 20ad42c feat: task 11 - matrix diagonal
| * 4cf3b1d feat: task 10 - bubble and insertion sort
| * 3e0eb72 feat: task 09 - array statistics
| * 30e407c feat: task 08 - fizzbuzz
| * 35d64b2 feat: task 07 - reverse string
| * f47f389 feat: task 06 - digit sum
| * 8ff704b feat: task 05 - multiplication table
| * aeab50c feat: task 04 - even or odd
| * 445988a feat: task 03 - calculator with division by zero check
| * 554c28d feat: task 02 - primitive types
| * 00906e0 feat: task 01 - hello world and date
|/  
* 48dc985 chore: project skeleton and menu
```

### What I learned

Конфликт возникает, когда две ветки меняют одну и ту же строку. Git помечает обе версии маркерами, нужно оставить правильный текст, сделать add и commit.

## Task 35 - Branches and PR

### Commands

```
git add .gitignore .editorconfig
git commit -m "chore: add gitignore and editorconfig"
git checkout -b feature/task-35
git push -u origin feature/task-35
# Pull Request feature/task-35 -> main, squash-merge на GitHub
git checkout main
git pull
git checkout -b feature/rebase-demo
git rebase -i HEAD~3
git log --oneline
```

### PR link

(вставить ссылку на Pull Request)

### Rebase result (git log --oneline)

(вставить вывод после rebase)