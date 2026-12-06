/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mps.V20190612.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class SubmitHunyuan3DTaskRequest : AbstractModel
    {
        
        /// <summary>
        /// <p>指定模型特定版本号。默认使用系统当前所支持的3.1稳定版本</p><p>枚举值：</p><ul><li>3.1： 混元v3.1</li><li>3.6： 混元v3.6</li></ul>
        /// </summary>
        [JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>文生 3D 的提示词</p><p>入参限制：最长 1024 utf-8 字符</p>
        /// </summary>
        [JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>图生 3D 的图片 URL（http/https）</p>
        /// </summary>
        [JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>多视角图生 3D，至少 2 张，且必须包含 front 视角</p>
        /// </summary>
        [JsonProperty("MultiViewImages")]
        public ViewImage[] MultiViewImages{ get; set; }

        /// <summary>
        /// <p>生成类型</p><p>枚举值：</p><ul><li>Normal： 生成完整 3D 资产（几何 + 纹理）</li><li>Geometry： 只生成几何体（无纹理，输出速度更快）</li><li>Texture： 只生成纹理（需要传 MeshUrl）</li></ul><p>默认值：Normal</p>
        /// </summary>
        [JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>已有 3D 模型的 URL（仅支持 .glb / .obj）。传了 MeshUrl → 强制 GenerateType=Texture（贴纹理场景）</p>
        /// </summary>
        [JsonProperty("MeshUrl")]
        public string MeshUrl{ get; set; }

        /// <summary>
        /// <p>是否输出 PBR 材质</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("EnablePBR")]
        public bool? EnablePBR{ get; set; }

        /// <summary>
        /// <p>面片数，范围 [3000, 1500000]。仅 Normal / Geometry 分支生效, 范围[1500001，2000000]区间仅3.6版本有效</p><p>取值范围：[3000, 2000000]</p><p>默认值：500000</p>
        /// </summary>
        [JsonProperty("FaceCount")]
        public ulong? FaceCount{ get; set; }

        /// <summary>
        /// <p>是否保留 UV 展开</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("KeepUV")]
        public bool? KeepUV{ get; set; }

        /// <summary>
        /// <p>除默认返回的 obj + glb 外，附加输出的一种格式。当前仅支持 FBX</p>
        /// </summary>
        [JsonProperty("ResultFormat")]
        public string ResultFormat{ get; set; }

        /// <summary>
        /// <p>随机种子，同一 Seed 输入下结果可复现</p>
        /// </summary>
        [JsonProperty("Seed")]
        public ulong? Seed{ get; set; }

        /// <summary>
        /// <p>风格控制词</p>
        /// </summary>
        [JsonProperty("Style")]
        public string Style{ get; set; }

        /// <summary>
        /// <p>是否按 FaceCount 强制生成。false 时模型按几何误差调整面数</p><p>仅 3.6 的 gen / geometry 模型支持；3.1 或 texture 传入会报错</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("FaceStrictMode")]
        public bool? FaceStrictMode{ get; set; }

        /// <summary>
        /// <p>纹理贴图偏好：true 优先减少接缝，false 优先保留细节</p><p>仅 3.6 的 gen / texture 模型支持；3.1 传入会报错，Geometry 传入后忽略</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("SeamLess")]
        public bool? SeamLess{ get; set; }

        /// <summary>
        /// <p>纹理贴图分辨率</p><p>枚举值：</p><ul><li>2k： 2K</li><li>4k： 4K</li><li>8k： 8K</li></ul><p>仅 3.6 的 gen / texture 模型支持；3.1 传入会报错，Geometry 传入后忽略</p><p>默认值：4k</p>
        /// </summary>
        [JsonProperty("TexRes")]
        public string TexRes{ get; set; }

        /// <summary>
        /// <p>纹理贴图格式</p><p>枚举值：</p><ul><li>png： PNG</li><li>jpeg： JPEG</li><li>jpg： JPG</li><li>webp： WebP</li></ul><p>仅 3.6 的 gen / texture 模型支持；3.1 传入会报错，Geometry 传入后忽略</p><p>默认值：jpeg</p>
        /// </summary>
        [JsonProperty("TexFmt")]
        public string TexFmt{ get; set; }

        /// <summary>
        /// <p>是否将输入图中的光照效果烘焙到贴图。开启后贴图保留原图光影；关闭时去除光照，生成固有色贴图</p><p>仅 3.6 的 gen / texture 模型支持；3.1 传入会报错，Geometry 传入后忽略</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("BakeLighting")]
        public bool? BakeLighting{ get; set; }

        /// <summary>
        /// <p>AO（环境光遮蔽）强度</p><p>取值范围：[0, 1]</p><p>仅 3.6 的 views2gen（Normal）与 views2texture 支持；其他模型传入会报错，Geometry 传入后忽略</p><p>默认值：0</p>
        /// </summary>
        [JsonProperty("AoStrength")]
        public float? AoStrength{ get; set; }

        /// <summary>
        /// <p>是否额外输出 RMA 贴图</p><p>仅 3.6 的 image2texture / views2texture 支持；其他模型传入会报错</p><p>默认值：false</p>
        /// </summary>
        [JsonProperty("AddRma")]
        public bool? AddRma{ get; set; }

        /// <summary>
        /// <p>业务自定义水印内容，生成在图片右下角。去除换行与空格后最多 16 个字符</p><p>仅 3.6 的 image2texture / views2texture 支持；其他模型传入会报错</p>
        /// </summary>
        [JsonProperty("Footnote")]
        public string Footnote{ get; set; }

        /// <summary>
        /// <p>客户自己申请创建的COS存储桶</p>
        /// </summary>
        [JsonProperty("StoreCosParam")]
        public AigcStoreCosParam StoreCosParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelVersion", this.ModelVersion);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamArrayObj(map, prefix + "MultiViewImages.", this.MultiViewImages);
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamSimple(map, prefix + "MeshUrl", this.MeshUrl);
            this.SetParamSimple(map, prefix + "EnablePBR", this.EnablePBR);
            this.SetParamSimple(map, prefix + "FaceCount", this.FaceCount);
            this.SetParamSimple(map, prefix + "KeepUV", this.KeepUV);
            this.SetParamSimple(map, prefix + "ResultFormat", this.ResultFormat);
            this.SetParamSimple(map, prefix + "Seed", this.Seed);
            this.SetParamSimple(map, prefix + "Style", this.Style);
            this.SetParamSimple(map, prefix + "FaceStrictMode", this.FaceStrictMode);
            this.SetParamSimple(map, prefix + "SeamLess", this.SeamLess);
            this.SetParamSimple(map, prefix + "TexRes", this.TexRes);
            this.SetParamSimple(map, prefix + "TexFmt", this.TexFmt);
            this.SetParamSimple(map, prefix + "BakeLighting", this.BakeLighting);
            this.SetParamSimple(map, prefix + "AoStrength", this.AoStrength);
            this.SetParamSimple(map, prefix + "AddRma", this.AddRma);
            this.SetParamSimple(map, prefix + "Footnote", this.Footnote);
            this.SetParamObj(map, prefix + "StoreCosParam.", this.StoreCosParam);
        }
    }
}

