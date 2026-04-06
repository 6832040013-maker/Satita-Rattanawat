$env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
git init
git add .
git commit -m "Initial commit: Add simple C# Windows Form App"
git branch -M main
git remote add origin https://github.com/6832040013-maker/Satita-Rattanawat.git
git push -u origin main
