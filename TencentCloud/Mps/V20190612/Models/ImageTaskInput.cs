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

    public class ImageTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片编码配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeConfig")]
        public ImageEncodeConfig EncodeConfig{ get; set; }

        /// <summary>
        /// <p>图片增强配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnhanceConfig")]
        public ImageEnhanceConfig EnhanceConfig{ get; set; }

        /// <summary>
        /// <p>图片擦除配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseConfig")]
        public ImageEraseConfig EraseConfig{ get; set; }

        /// <summary>
        /// <p>盲水印配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlindWatermarkConfig")]
        public BlindWatermarkConfig BlindWatermarkConfig{ get; set; }

        /// <summary>
        /// <p>美颜配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeautyConfig")]
        public BeautyConfig BeautyConfig{ get; set; }

        /// <summary>
        /// <p>图片基础转换能力。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransformConfig")]
        public ImageTransformConfig TransformConfig{ get; set; }

        /// <summary>
        /// <p>Ai 换装配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiTryOnConfig")]
        public AiTryOnConfig AiTryOnConfig{ get; set; }

        /// <summary>
        /// <p>Ai套图配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiPosterSuiteConfig")]
        public AiPosterSuiteConfig AiPosterSuiteConfig{ get; set; }

        /// <summary>
        /// <p>生图任务配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateImageConfig")]
        public CreateImageConfig CreateImageConfig{ get; set; }

        /// <summary>
        /// <p>Ai抠图配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiCutoutConfig")]
        public AiCutoutConfig AiCutoutConfig{ get; set; }

        /// <summary>
        /// <p>Ai扩图配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiExpansionConfig")]
        public AiExpansionConfig AiExpansionConfig{ get; set; }

        /// <summary>
        /// <p>Ai分镜拆解配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiStoryboardConfig")]
        public AiStoryboardConfig AiStoryboardConfig{ get; set; }

        /// <summary>
        /// <p>图片理解配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnderstandImageConfig")]
        public UnderstandImageConfig UnderstandImageConfig{ get; set; }

        /// <summary>
        /// <p>图片质量评估配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageQualityConfig")]
        public ImageQualityConfig ImageQualityConfig{ get; set; }

        /// <summary>
        /// <p>图层融合配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiComposeConfig")]
        public AiComposeConfig AiComposeConfig{ get; set; }

        /// <summary>
        /// <p>图层分离配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiDecomposeConfig")]
        public AiDecomposeConfig AiDecomposeConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "EncodeConfig.", this.EncodeConfig);
            this.SetParamObj(map, prefix + "EnhanceConfig.", this.EnhanceConfig);
            this.SetParamObj(map, prefix + "EraseConfig.", this.EraseConfig);
            this.SetParamObj(map, prefix + "BlindWatermarkConfig.", this.BlindWatermarkConfig);
            this.SetParamObj(map, prefix + "BeautyConfig.", this.BeautyConfig);
            this.SetParamObj(map, prefix + "TransformConfig.", this.TransformConfig);
            this.SetParamObj(map, prefix + "AiTryOnConfig.", this.AiTryOnConfig);
            this.SetParamObj(map, prefix + "AiPosterSuiteConfig.", this.AiPosterSuiteConfig);
            this.SetParamObj(map, prefix + "CreateImageConfig.", this.CreateImageConfig);
            this.SetParamObj(map, prefix + "AiCutoutConfig.", this.AiCutoutConfig);
            this.SetParamObj(map, prefix + "AiExpansionConfig.", this.AiExpansionConfig);
            this.SetParamObj(map, prefix + "AiStoryboardConfig.", this.AiStoryboardConfig);
            this.SetParamObj(map, prefix + "UnderstandImageConfig.", this.UnderstandImageConfig);
            this.SetParamObj(map, prefix + "ImageQualityConfig.", this.ImageQualityConfig);
            this.SetParamObj(map, prefix + "AiComposeConfig.", this.AiComposeConfig);
            this.SetParamObj(map, prefix + "AiDecomposeConfig.", this.AiDecomposeConfig);
        }
    }
}

