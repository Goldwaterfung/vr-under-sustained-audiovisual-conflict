import re

def latex_to_text(latex_content):
    # 1. Remove preamble
    if "\\begin{document}" in latex_content:
        latex_content = latex_content.split("\\begin{document}", 1)[1]
    
    if "\\end{document}" in latex_content:
        latex_content = latex_content.split("\\end{document}", 1)[0]

    # 2. Remove comments
    latex_content = re.sub(r'%.*?\n', '\n', latex_content)

    # 3. Handle special LaTeX commands/syntax
    
    # Remove common commands that wrap everything else
    latex_content = re.sub(r'\\twocolumn\[\{(.*?)\}\]', r'\1', latex_content, flags=re.DOTALL)
    latex_content = re.sub(r'\\begin\{center\}(.*?)\\end\{center\}', r'\1', latex_content, flags=re.DOTALL)

    # Handle \makeicvrtitle{...}
    latex_content = re.sub(r'\\makeicvrtitle\{(.*?)\}', r'\n\1\n', latex_content, flags=re.DOTALL)
    
    # Handle \section{...}, \subsection{...}
    latex_content = re.sub(r'\\section\*?\{(.*?)\}', r'\n\1\n', latex_content)
    latex_content = re.sub(r'\\subsection\*?\{(.*?)\}', r'\n\1\n', latex_content)
    
    # Handle \textit{...}, \textbf{...}, \bf, \scshape etc.
    latex_content = re.sub(r'\\textit\{(.*?)\}', r'\1', latex_content)
    latex_content = re.sub(r'\\textbf\{(.*?)\}', r'\1', latex_content)
    latex_content = re.sub(r'\\textbf---', '---', latex_content) # Specific cleanup for keywords
    latex_content = re.sub(r'\\bfseries', '', latex_content)
    latex_content = re.sub(r'\\bf', '', latex_content)
    latex_content = re.sub(r'\\scshape', '', latex_content)
    latex_content = re.sub(r'\\itshape', '', latex_content)
    latex_content = re.sub(r'\\normalsize', '', latex_content)
    latex_content = re.sub(r'\\Large', '', latex_content, flags=re.IGNORECASE)
    latex_content = re.sub(r'\\fontsize\{.*?\}\{.*?\}\\selectfont', '', latex_content)
    latex_content = re.sub(r'\\vspace\{.*?\}', '', latex_content)
    latex_content = re.sub(r'\\par', '\n', latex_content)
    
    # Handle \enquote{...}
    latex_content = re.sub(r'\\enquote\{(.*?)\}', r'"\1"', latex_content)
    
    # Handle \cite{...}
    latex_content = re.sub(r'\\cite\{.*?\}', '[Ref]', latex_content)
    
    # Handle \cref{...}, \Cref{...}
    latex_content = re.sub(r'\\cref\{(.*?)\}', r'\1', latex_content)
    latex_content = re.sub(r'\\Cref\{(.*?)\}', r'\1', latex_content)
    
    # Handle \label{...}
    latex_content = re.sub(r'\\label\{.*?\}', '', latex_content)
    
    # Handle equations \begin{equation} ... \end{equation}
    def clean_math(match):
        math = match.group(1).strip()
        # Very basic cleaning of math
        math = math.replace('\\Delta\\sigma', 'Delta-sigma')
        math = math.replace('\\theta', 'theta')
        math = math.replace('\\phi', 'phi')
        math = math.replace('\\arccos', 'arccos')
        math = math.replace('\\sin', 'sin')
        math = math.replace('\\cos', 'cos')
        math = math.replace('\\text', '')
        math = math.replace('\\mathrm', '')
        math = math.replace('{', '(').replace('}', ')')
        math = re.sub(r'\\!', '', math)
        return f'\n[Equation: {math}]\n'

    latex_content = re.sub(r'\\begin\{equation\}(.*?)\\end\{equation\}', clean_math, latex_content, flags=re.DOTALL)
    
    # Handle figures and tables (remove them but keep caption if possible)
    def clean_env(match):
        env_content = match.group(2)
        caption_match = re.search(r'\\caption\{(.*?)\}', env_content, flags=re.DOTALL)
        if caption_match:
            caption = caption_match.group(1)
            # Clean caption tags
            caption = re.sub(r'\\cref\{.*?\}', '[Ref]', caption)
            caption = re.sub(r'\\textit\{(.*?)\}', r'\1', caption)
            caption = re.sub(r'\\textbf\{(.*?)\}', r'\1', caption)
            return f'\n[Image/Table: {caption.strip()}]\n'
        return '\n[Media Object]\n'

    latex_content = re.sub(r'\\begin\{(figure\*?|table\*?)\}(.*?)\\end\{\1\}', clean_env, latex_content, flags=re.DOTALL)

    # Handle tabular
    latex_content = re.sub(r'\\begin\{tabular\}.*?\\end\{tabular\}', '[Table Content]', latex_content, flags=re.DOTALL)
    
    # Handle lists \begin{description} ... \end{description}
    latex_content = re.sub(r'\\begin\{description\}', '', latex_content)
    latex_content = re.sub(r'\\end\{description\}', '', latex_content)
    latex_content = re.sub(r'\\item\[(.*?)\]', r'\n- \1: ', latex_content)

    # Handle bibliography
    latex_content = re.sub(r'\\begin\{thebibliography\}\{.*?\}', '\nREFERENCES\n', latex_content)
    latex_content = re.sub(r'\\end\{thebibliography\}', '', latex_content)
    latex_content = re.sub(r'\\bibitem\{(.*?)\}', r'\n[\1] ', latex_content)

    # Handle remaining generic commands \cmd{...} -> ...
    latex_content = re.sub(r'\\(\w+)\{(.*?)\}', r'\2', latex_content)
    
    # Handle simple macros like \---
    latex_content = latex_content.replace('\\---', '---')
    latex_content = latex_content.replace('~', ' ')
    latex_content = latex_content.replace('\\_', '_')
    latex_content = latex_content.replace('\\$', '$')
    latex_content = latex_content.replace('\\%', '%')
    latex_content = latex_content.replace('\\&', '&')
    latex_content = latex_content.replace('\\lately', 'lately') # random fix for possible broken words
    latex_content = latex_content.replace('\\l{}', 'l') # fix for Malecki
    
    # Remove environments like center, subfigure etc content if they were nested
    # But be careful not to remove too much.
    latex_content = re.sub(r'\\begin\{center\}(.*?)\\end\{center\}', r'\1', latex_content, flags=re.DOTALL)
    latex_content = re.sub(r'\\begin\{subfigure\}.*?\\end\{subfigure\}', '', latex_content, flags=re.DOTALL)
    
    # Final cleanup of excessive whitespace
    latex_content = re.sub(r'\n\s*\n', '\n\n', latex_content)
    latex_content = re.sub(r' +', ' ', latex_content)
    
    return latex_content.strip()

with open('Research.tex', 'r') as f:
    content = f.read()

text_content = latex_to_text(content)

with open('research.txt', 'w') as f:
    f.write(text_content)
