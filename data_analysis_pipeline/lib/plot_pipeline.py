import matplotlib.pyplot as plt
import matplotlib.patches as patches
from pathlib import Path

def generate_pipeline_figure(output_path):
    # Create figure with 2-column width (e.g. 12 inches) and concise height
    fig, ax = plt.subplots(figsize=(14.0, 3.4), dpi=300)
    ax.set_xlim(-0.2, 13.8)
    ax.set_ylim(-0.15, 3.25)
    ax.axis("off")

    # Define beautiful academic/corporate pastel colors (modern HSL-like palettes)
    c_input = "#E3F2FD"      # Soft blue
    c_process = "#EDE7F6"    # Soft purple
    c_metrics = "#FFF3E0"    # Soft amber
    c_filter = "#FFEBEE"     # Soft red
    c_agg = "#E0F2F1"        # Soft teal
    c_output = "#E8F5E9"     # Soft green
    c_discard = "#F5F5F5"    # Light gray
    
    border_color = "#37474F" # Slate gray border
    
    # Helper to draw a shadowed rectangle box
    def draw_box(x, y, w, h, bg_color, title, body, border=border_color):
        # 1. Subtle soft shadow box behind the main box
        shadow = patches.Rectangle(
            (x + 0.04, y - 0.04), w, h,
            facecolor="#E0E0E0",
            edgecolor="none",
            zorder=1
        )
        ax.add_patch(shadow)
        
        # 2. Main content box
        box = patches.Rectangle(
            (x, y), w, h,
            facecolor=bg_color,
            edgecolor=border,
            linewidth=1.2,
            zorder=2
        )
        ax.add_patch(box)
        
        # 3. Add Title (bold, elegant)
        ax.text(
            x + w/2, y + h - 0.26,
            title,
            ha="center", va="center",
            fontsize=8.2, fontweight="bold",
            color="#263238",
            zorder=3
        )
        
        # 4. Add Body (left-aligned with padding if bullet list, centered otherwise)
        is_bullet = "•" in body or "\n" in body
        if is_bullet:
            ax.text(
                x + 0.10, y + (h - 0.30)/2,
                body,
                ha="left", va="center",
                fontsize=6.8,
                color="#37474F",
                linespacing=1.2,
                zorder=3
            )
        else:
            ax.text(
                x + w/2, y + (h - 0.30)/2,
                body,
                ha="center", va="center",
                fontsize=7.0,
                color="#37474F",
                linespacing=1.2,
                zorder=3
            )
        
    # Helper to draw a styled directional arrow
    def draw_arrow(x1, y1, x2, y2, color="#546E7A", text=""):
        ax.annotate(
            text,
            xy=(x2, y2), xytext=(x1, y1),
            arrowprops=dict(
                arrowstyle="-|>",
                color=color,
                lw=1.8,
                mutation_scale=10,
                shrinkA=1, shrinkB=1
            ),
            ha="center", va="bottom",
            fontsize=7.2, fontweight="bold", color=color,
            zorder=1
        )

    # --- Draw boxes ---

    # 1. Raw Input
    draw_box(
        x=0.0, y=1.3, w=2.0, h=1.6,
        bg_color=c_input,
        title="1. Raw Input Logs",
        body="• Raw Unity logs\n• Real-time HMD gaze\n• Hand pointer coordinates\n• 20 active participants"
    )

    # 2. Alignment
    draw_box(
        x=2.3, y=1.3, w=2.0, h=1.6,
        bg_color=c_process,
        title="2. Data Alignment",
        body="• Extract individual trials\n• Align gaze & hand logs\n• Calculate target directions\n• Separate trials by order"
    )
    draw_arrow(2.0, 2.1, 2.3, 2.1)

    # 3. Geometric Metrics
    draw_box(
        x=4.6, y=0.9, w=2.3, h=2.2,
        bg_color=c_metrics,
        title="3. Metric Calculation",
        body="• Angular Error (\u0394\u03c3):\n  Hand-to-sound offset\n• Capture Index (VBI):\n  Visual bias decoy pull\n• Front-Back Confusion:\n  Mirror-hemisphere flag\n• Head-Hand Offset:\n  Gaze-to-hand offset"
    )
    draw_arrow(4.3, 2.1, 4.6, 2.1)

    # 4. Outlier Filtering
    draw_box(
        x=7.2, y=1.3, w=2.1, h=1.6,
        bg_color=c_filter,
        title="4. Quality Filters",
        body="• Remove practice trials\n• Remove fast misclicks\n  (Pointing time < 150ms)\n• Remove slow delays\n  (Outlier delay filter)"
    )
    draw_arrow(6.9, 2.1, 7.2, 2.1)

    # Discard branch (vertical offset)
    draw_box(
        x=7.2, y=0.0, w=2.1, h=0.95,
        bg_color=c_discard,
        title="Excluded Trials",
        body="Examples of exclusions:\n• Warm-up practice trials\n• Accidental quick click\n• Inattentive delay/afk"
    )
    draw_arrow(8.25, 1.3, 8.25, 0.95, color="#C62828", text="Exclusions")

    # 5. Statistical Aggregation
    draw_box(
        x=9.6, y=1.3, w=2.0, h=1.6,
        bg_color=c_agg,
        title="5. Data Aggregation",
        body="• Group trial attempts\n• Compute subject averages\n• Summarize error rates\n• Pool all participant logs"
    )
    draw_arrow(9.3, 2.1, 9.6, 2.1)

    # 6. Outputs
    draw_box(
        x=11.9, y=1.3, w=1.9, h=1.6,
        bg_color=c_output,
        title="6. Final Outputs",
        body="• Cleaned trial database\n• Subject-level medians\n• Standard CSV formats\n• Input for ANOVA / LMM"
    )
    draw_arrow(11.6, 2.1, 11.9, 2.1)

    plt.savefig(output_path, dpi=300, bbox_inches="tight")
    plt.savefig(output_path.with_suffix(".pdf"), bbox_inches="tight")
    plt.close()

if __name__ == "__main__":
    out_dir = Path("analysis_outputs/figures")
    out_dir.mkdir(parents=True, exist_ok=True)
    generate_pipeline_figure(out_dir / "A4_data_process_pipeline.png")
    print("Horizontal pipeline flowchart generated successfully!")
