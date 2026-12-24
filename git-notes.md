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
## Task 46 - git stash

```n$ git status --short
 M README.md
?? CSharpPracticum.sln
?? level2-git.ps1
?? level3-git.ps1
?? level3-resume.ps1
```n
```n$ git stash
warning: in the working copy of 'README.md', LF will be replaced by CRLF the next time Git touches it
Saved working directory and index state WIP on level-3: ee1683e feat: task 50 - add git bisect task
```n
```n$ git stash list (до pop)
stash@{0}: WIP on level-3: ee1683e feat: task 50 - add git bisect task
```n
```n$ git stash pop
On branch level-3
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
	modified:   README.md

Untracked files:
  (use "git add <file>..." to include in what will be committed)
	CSharpPracticum.sln
	level2-git.ps1
	level3-git.ps1
	level3-resume.ps1

no changes added to commit (use "git add" and/or "git commit -a")
Dropped refs/stash@{0} (987247215573fd56c218530b6c67a6d9a6699c1f)
```n
```n$ git stash list (после pop)
(пусто)
```n
## Task 47 - rebase -i (squash)

```n$ git log --oneline -n 5 (до)
16dfbca chore: squash demo 4
f223e64 chore: squash demo 3
960ba89 chore: squash demo 2
b66deaf chore: squash demo 1
ee1683e feat: task 50 - add git bisect task
```n
```n$ git rebase -i HEAD~4 (2-4 строки pick заменены на squash)
Rebasing (2/4)
Rebasing (3/4)
[detached HEAD 492eef3] chore: squash demo (4 commits in 1)
 Date: Thu Dec 24 13:56:39 2026 +0300
 1 file changed, 4 insertions(+)
 create mode 100644 squash-demo.txt
Rebasing (4/4)
Successfully rebased and updated refs/heads/feature/squash-demo.
```n
```n$ git log --oneline -n 2 (после)
492eef3 chore: squash demo (4 commits in 1)
ee1683e feat: task 50 - add git bisect task
```n
## Task 49 - reflog

```n$ git reset --hard HEAD~1
HEAD is now at ee1683e feat: task 50 - add git bisect task
```n
```n$ git reflog -n 5
ee1683e HEAD@{0}: reset: moving to HEAD~1
2700a46 HEAD@{1}: commit: chore: reflog demo
ee1683e HEAD@{2}: checkout: moving from level-3 to feature/reflog-demo
ee1683e HEAD@{3}: checkout: moving from feature/squash-demo to level-3
492eef3 HEAD@{4}: rebase (finish): returning to refs/heads/feature/squash-demo
```n
```n$ git reset --hard 2700a46ae17bd9e13b0b18fce1c0d4caa0c0dc2d
HEAD is now at 2700a46 chore: reflog demo
```n
```n$ git reflog -n 5 (после восстановления)
2700a46 HEAD@{0}: reset: moving to 2700a46ae17bd9e13b0b18fce1c0d4caa0c0dc2d
ee1683e HEAD@{1}: reset: moving to HEAD~1
2700a46 HEAD@{2}: commit: chore: reflog demo
ee1683e HEAD@{3}: checkout: moving from level-3 to feature/reflog-demo
ee1683e HEAD@{4}: checkout: moving from feature/squash-demo to level-3
```n
```n$ git log --oneline -n 3
2700a46 chore: reflog demo
ee1683e feat: task 50 - add git bisect task
a350f38 feat: task 49 - add git reflog task
```n
## Task 50 - bisect

```n$ git bisect start
status: waiting for both 'good' and 'bad' commits
```n
```n$ git bisect bad
status: waiting for 'good' commit(s), 'bad' commit known
```n
```n$ git bisect good 151aed4760a158c3e8327143bd2246483b772659
Bisecting: 5 revisions left to test after this (roughly 3 steps)
[6dac894af5886f82c321cd6cc02f5c1936e313cb] feat: bisect demo step 6
```n
```n$ git bisect good
Bisecting: 2 revisions left to test after this (roughly 2 steps)
[203ea8388c76f6213136912711601e1a894fe7a3] feat: bisect demo step 9
```n
```n$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 1 step)
[2582ca33da6b09891081150ed12862a74052bba5] feat: bisect demo step 8
```n
```n$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[d7385dd76dcf7241cb28095cda4ba1209d7d0bea] refactor: simplify add
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect bad
d7385dd76dcf7241cb28095cda4ba1209d7d0bea is the first 'bad' commit
commit d7385dd76dcf7241cb28095cda4ba1209d7d0bea
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:50 2026 +0300

    refactor: simplify add

 bisect-demo/Add.ps1     | 2 +-
 bisect-demo/history.txt | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
```n
```n$ git bisect reset
Previous HEAD position was d7385dd refactor: simplify add
Switched to branch 'feature/bisect-demo'
```n
## Task 48 - tags

```n$ git tag -a v1.0.0 -m "Release v1.0.0"
(пусто)
```n
```n$ git tag
v1.0.0
```n
```n$ git push origin v1.0.0
To https://github.com/krutoioda/CSharpPracticum.git
 * [new tag]         v1.0.0 -> v1.0.0
```n
```n$ git show v1.0.0
tag v1.0.0
Tagger: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:57 2026 +0300

Release v1.0.0

commit 4b60219dae8f14380561a6b265bf4125e01b34e2
Merge: f1c3c94 ee1683e
Author: krutoioda <zxel0428@gmail.com>
Date:   Thu Dec 24 13:56:56 2026 +0300

    merge: level-3 into main

```n