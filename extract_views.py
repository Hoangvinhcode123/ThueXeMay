import os

md_path = "/Users/tranduonghoangvinh/Desktop/Thuexemay/claude.md"
base_dir = "/Users/tranduonghoangvinh/Desktop/Thuexemay/Thuexemay"

with open(md_path, 'r', encoding='utf-8') as f:
    lines = f.readlines()

current_file = None
current_content = []
in_code_block = False

for i in range(len(lines)):
    line = lines[i]
    if line.startswith("### `Views/"):
        current_file = line.strip().split("`")[1]
        current_content = []
    elif current_file and line.startswith("```razor"):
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
    elif in_code_block:
        current_content.append(line)

print("Done extracting views.")
