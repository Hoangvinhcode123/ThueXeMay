import os

md_path = "/Users/tranduonghoangvinh/Desktop/Thuexemay/claude.md"
base_dir = "/Users/tranduonghoangvinh/Desktop/Thuexemay"

targets = {
    "### 4.1 Dockerfile": ("Dockerfile", "```dockerfile"),
    "### 4.2 docker-compose.yml": ("docker-compose.yml", "```yaml"),
    "### 4.3 docker-compose.dev.yml": ("docker-compose.dev.yml", "```yaml"),
    "### 4.4 Nginx config": ("nginx/nginx.conf", "```nginx")
}

with open(md_path, 'r', encoding='utf-8') as f:
    lines = f.readlines()

current_file = None
current_content = []
in_code_block = False
code_type = ""

for i in range(len(lines)):
    line = lines[i]
    line_stripped = line.strip()
    
    if line_stripped in targets:
        current_file = targets[line_stripped][0]
        code_type = targets[line_stripped][1]
        current_content = []
    elif current_file and line.startswith(code_type):
        in_code_block = True
    elif current_file and line.startswith("```") and in_code_block:
        in_code_block = False
        # write the file
        full_path = os.path.join(base_dir, current_file)
        os.makedirs(os.path.dirname(full_path), exist_ok=True)
        with open(full_path, 'w', encoding='utf-8') as out_f:
            out_f.writelines(current_content)
        print(f"Wrote {full_path}")
        current_file = None
        current_content = []
        code_type = ""
    elif in_code_block:
        current_content.append(line)

print("Done extracting docker files.")
