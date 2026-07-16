import os
import codecs

def convert_encoding(root_dir):
    for root, dirs, files in os.walk(root_dir):
        for file in files:
            if file.endswith(('.c', '.h', '.txt')):
                file_path = os.path.join(root, file)
                try:
                    # 读取ANSI编码文件
                    with open(file_path, 'r', encoding='utf-8-sig') as f:
                        content = f.read()
                    
                    # 写入Unicode编码文件
                    with open(file_path, 'w', encoding='ansi') as f:
                        f.write(content)
                    
                    print(f"成功转换: {file_path}")
                except Exception as e:
                    print(f"转换失败 {file_path}: {str(e)}")

if __name__ == "__main__":
    current_dir = os.getcwd()
    print(f"开始转换当前目录及子目录下的.c/.h.txt文件: {current_dir}")
    convert_encoding(current_dir)
    print("转换完成")
os.system("pause");