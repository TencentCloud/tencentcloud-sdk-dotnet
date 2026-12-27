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
    using System.Collections.Generic;

    public class SubmitHunyuan3DTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指定模型版本号，决定按意图路由到的下游模型。未传时默认 3.1。</p><p>枚举值：</p><ul><li>3.1： 混元 v3.1 系列（兼容旧请求）</li><li>3.6： 混元 v3.6 旗舰版，支持 1000 至 2000000 面，纹理支持 2k/4k/8k（默认 4k）</li><li>3.6-flash： 混元 v3.6 极速版，支持 1000 至 2000000 面，纹理支持 2k/4k（默认 2k），生成速度约为旗舰版 1/3</li></ul><p>兼容带 v 前缀的写法（如 v3.6-flash）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>文生 3D 的提示词。输入维度为 Prompt 时必填，适用于 text2gen（GenerateType 为 Normal 或未传）与 text2geometry（GenerateType=Geometry）场景；建议单次聚焦单一主体。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>图生 3D 的参考图片 URL（http/https）。适用于 image2gen / image2geometry，以及配合 MeshUrl 的 image2texture（图生纹理）。支持 jpeg / jpg / png / webp，要求分辨率大于 128x128、大小小于 10MB。不支持 Base64；与 Prompt 同时传入时按 ImageUrl 处理，与 MultiViewImages 同时传入时以 MultiViewImages 为准。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>多视角图生 3D 的视角图片数组。适用于 views2gen / views2geometry / views2texture。数量要求 2 至 8 张，必须包含 front 视角，且除 front 外至少提供 1 个其他视角；同一 ViewType 不允许重复；每项必须提供 ViewImageUrl。图片要求同 ImageUrl：jpeg / jpg / png / webp，分辨率大于 128x128，大小小于 10MB。与 ImageUrl 同时传入时以 MultiViewImages 为准。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiViewImages")]
        public ViewImage[] MultiViewImages{ get; set; }

        /// <summary>
        /// <p>生成类型，默认 Normal。与输入维度组合路由到下游模型：</p><ul><li>Normal： 生成完整 3D 资产（几何 + 纹理）；Prompt 对应 text2gen，ImageUrl 对应 image2gen，MultiViewImages 对应 views2gen</li><li>Geometry： 只生成几何体（无纹理）；Prompt 对应 text2geometry，ImageUrl 对应 image2geometry，MultiViewImages 对应 views2geometry</li><li>Texture： 只生成纹理，需同时提供 MeshUrl；ImageUrl 对应 image2texture，MultiViewImages 对应 views2texture</li></ul><p>传了 MeshUrl 时最终生效值强制为 Texture。网关仅校验该字段枚举，传入 Normal / Geometry / Texture 之外的值返回 InvalidParameter.InvalidGenerateType。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>已有 3D 模型的 URL，仅支持 .glb / .obj 后缀；其他后缀不会下发。</p><p>传了 MeshUrl 后最终生效 GenerateType 强制为 Texture，并需同时提供 ImageUrl（路由到 image2texture）或 MultiViewImages（路由到 views2texture）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeshUrl")]
        public string MeshUrl{ get; set; }

        /// <summary>
        /// <p>是否输出 PBR 材质（基于物理的渲染）。默认 false。适用于 Normal（gen）与 Texture 场景；Geometry 场景不涉及纹理。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePBR")]
        public bool? EnablePBR{ get; set; }

        /// <summary>
        /// <p>生成的目标面数（建议值）。仅 Normal / Geometry 场景生效，Texture 场景忽略。配合 FaceStrictMode=true 可按目标面数强制生成。</p><p>取值范围与默认值随 ModelVersion 不同：</p><ul><li>3.1： 取值范围 [3000, 1500000]，默认 500000</li><li>3.6 / 3.6-flash： 取值范围 [1000, 2000000]，默认 2000000</li></ul><p>Query 回显该字段时，未传按 500000 回显。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceCount")]
        public ulong? FaceCount{ get; set; }

        /// <summary>
        /// <p>是否保留已有模型的 UV 展开。默认 false。仅 Texture 场景（配合 MeshUrl，image2texture / views2texture）支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepUV")]
        public bool? KeepUV{ get; set; }

        /// <summary>
        /// <p>除默认返回的 OBJ / GLB 外附加输出的格式。当前仅支持 FBX（映射下游 enable_fbx_url=true），其他值不会下发。仅 Normal（gen）模型支持；Geometry / Texture 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultFormat")]
        public string ResultFormat{ get; set; }

        /// <summary>
        /// <p>随机种子，取值范围 [1, 4294967295]；传 0 或不传时随机。适用于 Normal / Geometry 场景；Texture 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seed")]
        public ulong? Seed{ get; set; }

        /// <summary>
        /// <p>文生 3D 的纹理风格，默认空串（不带风格）。可选值：qinghuaci、china_style、sculpture、cartoon、cyberpunk。仅文生场景（text2gen / text2geometry）生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Style")]
        public string Style{ get; set; }

        /// <summary>
        /// <p>是否按 FaceCount 强制生成面数：true 严格按目标面数生成，false 由模型按几何误差调整面数。默认 false。适用于 3.6 / 3.6-flash 的 Normal（gen）与 Geometry 场景；3.1 与 Texture 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceStrictMode")]
        public bool? FaceStrictMode{ get; set; }

        /// <summary>
        /// <p>纹理贴图偏好：true 优先减少接缝，false 优先保留细节。默认 false。适用于 3.6 / 3.6-flash 的 Normal（gen）与 Texture 场景；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeamLess")]
        public bool? SeamLess{ get; set; }

        /// <summary>
        /// <p>纹理贴图分辨率。可选值：2k、4k、8k。</p><ul><li>3.6： 支持 2k / 4k / 8k，默认 4k</li><li>3.6-flash： 支持 2k / 4k，默认 2k（不支持 8k）</li></ul><p>仅 3.6 / 3.6-flash 的 Normal（gen）与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TexRes")]
        public string TexRes{ get; set; }

        /// <summary>
        /// <p>纹理贴图格式。可选值：png、jpeg、jpg、webp。默认 jpeg。仅 3.6 / 3.6-flash 的 Normal（gen）与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TexFmt")]
        public string TexFmt{ get; set; }

        /// <summary>
        /// <p>是否将输入图中的光照效果烘焙到贴图：true 保留原图光影，false 去除光照生成固有色贴图。默认 false。仅 3.6 / 3.6-flash 的 Normal（gen）与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BakeLighting")]
        public bool? BakeLighting{ get; set; }

        /// <summary>
        /// <p>AO（环境光遮蔽）强度，取值范围 [0, 1]，默认 0。支持范围：3.6 为 views2gen（Normal）与 views2texture；3.6-flash 为 text2gen / image2gen / views2gen（Normal）与 image2texture / views2texture。Geometry 及其他模型不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AoStrength")]
        public float? AoStrength{ get; set; }

        /// <summary>
        /// <p>是否额外输出 RMA 贴图。默认 false。仅 3.6 / 3.6-flash 的 image2texture / views2texture 支持；其他模型不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddRma")]
        public bool? AddRma{ get; set; }

        /// <summary>
        /// <p>业务自定义水印内容，生成在图片右下角。去除换行与空格后最多 16 个字符。支持 3.6 / 3.6-flash 的 gen（Normal）、text2geometry 及 image2texture / views2texture；image2geometry / views2geometry 不支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Footnote")]
        public string Footnote{ get; set; }

        /// <summary>
        /// <p>客户自有 COS 存储桶转存参数。传入后 Query 返回的模型文件与预览图 URL 会转存到指定桶并改写为桶内 URL；不传则使用服务端默认桶转存。需提前创建并授权对应角色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoreCosParam")]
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

