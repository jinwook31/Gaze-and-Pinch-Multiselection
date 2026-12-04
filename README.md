# Gaze-and-Pinch-Multiselection

**Gaze+Pinch Multiselection (Serial and Parallel Techniques)**

This repository contains the Unity project code and implementations for novel multi-selection techniques in XR (Extended Reality) environments. By combining **Gaze** and **Pinch** gestures, our research explores intuitive and efficient ways to select multiple targets through both serial and parallel approaches.



## 🛠 Techniques

### 1. Serial Multiselection (PinchCatcher)

![PinchCatcher Technique](https://github.com/jinwook31/Gaze-and-Pinch-Multiselection/blob/main/Figures/pinchcatcher.png?raw=true)

**PinchCatcher** is an interaction technique that enables fluid multi-selection by leveraging eye-gaze and hand-pinch sequentially. It allows users to continuously select and manipulate multiple targets with minimal physical fatigue. Details of each technique are provided below. For more in-depth information, please refer to our paper.

![Main Interaction](https://github.com/jinwook31/Gaze-and-Pinch-Multiselection/blob/main/Figures/Main_Interaction.jpg?raw=true)

* 📄 **Paper:** [PinchCatcher: Enabling Multi-selection for Gaze+Pinch (CHI 2025)](https://dl.acm.org/doi/10.1145/3706598.3713530)

<br>
<br>

### 2. Parallel Multiselection (AreaCatcher)

![AreaCatcher Technique](https://github.com/jinwook31/Gaze-and-Pinch-Multiselection/blob/main/Figures/AreaCatcher.png?raw=true)

**AreaCatcher** is an interaction technique that enables parallel multi-selection for Gaze+Pinch, letting users select multiple targets at once by defining a selection area. A thumb-to-finger microgesture (semi-pinch, micro-tap, or middle-pinch) serves as a quasi-mode to activate area selection, while the area itself is controlled by either gaze or hand pointing. The selected targets can then be manipulated directly with standard Gaze+Pinch. For more in-depth information, please refer to our paper.

![Main Interaction](https://github.com/jinwook31/Gaze-and-Pinch-Multiselection/blob/main/Figures/parallel_tech.jpg?raw=true)

* 📄 **Paper:** AreaCatcher: Microgesture-Based Quasi-mode Parallel Multi-selection for Gaze+Pinch - *Conditionally Accepted (Soon to be published)*
* 📄 **Arxiv:** [AreaCatcher (Arxiv Paper)](https://arxiv.org/abs/2612.05181)


## 🎥 Demo Video

Check out our demonstration video to see the techniques in action:

**PinchCatcher (Serial Multiselection)**

[![PinchCatcher Demo Video](https://img.youtube.com/vi/oVrsMkHCTj0/0.jpg)](https://www.youtube.com/watch?v=oVrsMkHCTj0)

<br>

**AreaCatcher (Parallel Multiselection)**

[![AreaCatcher Demo Video](https://img.youtube.com/vi/scmn4LFC-Cg/0.jpg)](https://www.youtube.com/watch?v=scmn4LFC-Cg)


*(Click the image or link above to watch the video on YouTube)*



## 📜 Citation

If you use this code or find our techniques helpful in your research, please cite our papers:

```bibtex
@inproceedings{kim2025pinchcatcher,
  title={Pinchcatcher: Enabling multi-selection for gaze+ pinch},
  author={Kim, Jinwook and Park, Sangmin and Zhou, Qiushi and Gonzalez-Franco, Mar and Lee, Jeongmi and Pfeuffer, Ken},
  booktitle={Proceedings of the 2025 CHI Conference on Human Factors in Computing Systems},
  pages={1--16},
  year={2025}
}

@misc{kim2026areacatcher,
  title={AreaCatcher: Microgesture-Based Quasi-mode Parallel Multi-selection for Gaze+Pinch},
  author={Kim, Jinwook and Lee, Chaeeun and Surale, Hemant Bhaskar and Kang, Seokjun and Yoon, Sang Ho and Lee, Jeongmi and Pfeuffer, Ken},
  year={2026},
  eprint={2612.05181},
  archivePrefix={arXiv},
  primaryClass={cs.HC},
  doi={10.48550/arXiv.2612.05181},
  url={https://arxiv.org/abs/2612.05181}
}
```
