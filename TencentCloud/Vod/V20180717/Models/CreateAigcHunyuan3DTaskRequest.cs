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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class CreateAigcHunyuan3DTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p><b>点播<a href="/document/product/266/14574">应用</a> ID。从2023年12月25日起开通点播的客户，如访问点播应用中的资源（无论是默认应用还是新创建的应用），必须将该字段填写为应用 ID。</b></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>指定模型版本。</p><p>枚举值：</p><ul><li>3.1： 混元 v3.1 系列</li><li>3.6： 混元 v3.6 旗舰版，支持 1000 至 2000000 面，纹理支持 2k/4k/8k（默认 4k）</li><li>3.6-flash： 混元 v3.6 极速版，支持 1000 至 2000000 面，纹理支持 2k/4k（默认 2k），生成速度约为旗舰版 1/3。</li></ul><p>默认值：3.1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>生成 3D 模型的参考图片信息。</p><p>入参限制：数组长度最大为1。</p><p>ImageInfos、MultiViewImageInfos、Prompt 三个入参各自互斥，有且只能填写一个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfos")]
        public AigcHunyuan3DReferenceImageInfo[] ImageInfos{ get; set; }

        /// <summary>
        /// <p>用于生成 3D 模型的多视角图片信息。</p><p>入参限制：数组长度必须在2-8之间，且必须包含 front 视角。</p><p>ImageInfos、MultiViewImageInfos、Prompt 三个入参各自互斥，有且只能填写一个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiViewImageInfos")]
        public AigcHunyuan3DMultiViewImageInfo[] MultiViewImageInfos{ get; set; }

        /// <summary>
        /// <p>生成 3D 模型的提示词。</p><p>入参限制：最长 1024 个 utf-8 字符。</p><p>ImageInfos、MultiViewImageInfos、Prompt 三个入参各自互斥，有且只能填写一个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>生成类型。</p><p>枚举值：</p><ul><li>Normal： 生成完整 3D 资产（几何 + 纹理）；</li><li>Geometry： 只生成几何体（无纹理，输出速度更快）；</li><li>Texture： 只生成纹理（需要填写 MeshInfos）</li></ul><p>默认值：Normal</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>用于生成 3D 模型的参考 3D 模型。</p><p>入参限制：当填写 MeshInfos 时，则 GenerateType 取值必须为 Texture（贴纹理场景）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeshInfos")]
        public AigcHunyuan3DMeshInfo[] MeshInfos{ get; set; }

        /// <summary>
        /// <p>是否开启输出 PBR 材质。</p><p>枚举值：</p><ul><li>Enabled： 开启；</li><li>Disabled： 关闭。</li></ul><p>默认值：Disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePBR")]
        public string EnablePBR{ get; set; }

        /// <summary>
        /// <p>面片数。仅 GenerateType 取值为 Normal  和 Geometry 时生效。</p><p>取值范围：[3000, 1500000]</p><p>默认值：500000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceCount")]
        public long? FaceCount{ get; set; }

        /// <summary>
        /// <p>是否保留 UV 展开。</p><p>枚举值：</p><ul><li>Enabled： 保留；</li><li>Disabled： 不保留。</li></ul><p>默认值：Disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepUV")]
        public string KeepUV{ get; set; }

        /// <summary>
        /// <p>结果格式。除默认返回的 obj 和 glb 外，附加输出的一种格式。</p><p>枚举值：</p><ul><li>FBX： FBX 格式文件。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultFormat")]
        public string ResultFormat{ get; set; }

        /// <summary>
        /// <p>随机种子，同一 Seed 输入下结果可复现。</p><p>取值范围：[0, 2147483647]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seed")]
        public long? Seed{ get; set; }

        /// <summary>
        /// <p>风格控制词。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Style")]
        public string Style{ get; set; }

        /// <summary>
        /// <p>是否按 FaceCount 强制生成面数。</p><p>枚举值：</p><ul><li>Enabled： 强制。</li><li>Disabled： 不强制。</li></ul><p>默认值：Disabled</p><p>支持范围：3.6 / 3.6-flash 的 Normal（text2gen / image2gen / views2gen）与 Geometry（text2geometry / image2geometry / views2geometry）场景；3.1 与 Texture 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceStrictMode")]
        public string FaceStrictMode{ get; set; }

        /// <summary>
        /// <p>纹理贴图偏好，是否优先减少接缝。</p><p>枚举值：</p><ul><li>Enabled： 优先减少接缝。</li><li>Disabled： 优先保留细节。</li></ul><p>默认值：Disabled</p><p>支持范围：3.6 / 3.6-flash 的 Normal（text2gen / image2gen / views2gen）与 Texture（image2texture / views2texture）场景；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeamLess")]
        public string SeamLess{ get; set; }

        /// <summary>
        /// <p>纹理贴图分辨率，可选值：2k、4k、8k。支持范围：3.6 支持 2k/4k/8k，默认 4k；3.6-flash 支持 2k/4k，默认 2k，不支持 8k。仅 3.6 / 3.6-flash 的 Normal 与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TexRes")]
        public string TexRes{ get; set; }

        /// <summary>
        /// <p>纹理贴图格式，可选值：png、jpeg、jpg、webp，默认 jpeg。支持范围：仅 3.6 / 3.6-flash 的 Normal 与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TexFmt")]
        public string TexFmt{ get; set; }

        /// <summary>
        /// <p>是否将输入图中的光照效果烘焙到贴图。</p><p>枚举值：</p><ul><li>Enabled： 保留原图光影。</li><li>Disabled： 去除光照生成固有色贴图。</li></ul><p>默认值：Disabled</p><p>支持范围：仅 3.6 / 3.6-flash 的 Normal 与 Texture 场景支持；Geometry 场景不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BakeLighting")]
        public string BakeLighting{ get; set; }

        /// <summary>
        /// <p>AO（环境光遮蔽）强度。</p><p>取值范围：[0, 1]</p><p>默认值：0</p><p>支持范围：3.6 为 views2gen（Normal）与 views2texture；3.6-flash 为 text2gen / image2gen / views2gen（Normal）与 image2texture / views2texture。Geometry 及其他模型不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AoStrength")]
        public float? AoStrength{ get; set; }

        /// <summary>
        /// <p>是否额外输出 RMA 贴图。</p><p>枚举值：</p><ul><li>Enabled： 输出。</li><li>Disabled： 不输出。</li></ul><p>默认值：Disabled</p><p>支持范围：仅 3.6 / 3.6-flash 的 image2texture / views2texture 支持；其他模型不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddRma")]
        public string AddRma{ get; set; }

        /// <summary>
        /// <p>业务自定义水印内容，生成在图片右下角。去除换行和空格后最多 16 个字符。支持范围：3.6 / 3.6-flash 的 gen（Normal：text2gen / image2gen / views2gen）、text2geometry 及 image2texture / views2texture；image2geometry / views2geometry 不支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Footnote")]
        public string Footnote{ get; set; }

        /// <summary>
        /// <p>任务的输出媒体文件配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputConfig")]
        public AigcHunyuan3DOutputConfig OutputConfig{ get; set; }

        /// <summary>
        /// <p>用于去重的识别码，如果三天内曾有过相同的识别码的请求，则本次的请求会返回错误。最长 50 个字符，不带或者带空字符串表示不做去重。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>来源上下文，用于透传用户请求信息，音画质重生完成回调将返回该字段值，最长 1000 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionContext")]
        public string SessionContext{ get; set; }

        /// <summary>
        /// <p>任务的优先级，数值越大优先级越高，取值范围是 -10 到 10，不填代表 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TasksPriority")]
        public long? TasksPriority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "ModelVersion", this.ModelVersion);
            this.SetParamArrayObj(map, prefix + "ImageInfos.", this.ImageInfos);
            this.SetParamArrayObj(map, prefix + "MultiViewImageInfos.", this.MultiViewImageInfos);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamArrayObj(map, prefix + "MeshInfos.", this.MeshInfos);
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
            this.SetParamObj(map, prefix + "OutputConfig.", this.OutputConfig);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SessionContext", this.SessionContext);
            this.SetParamSimple(map, prefix + "TasksPriority", this.TasksPriority);
        }
    }
}

