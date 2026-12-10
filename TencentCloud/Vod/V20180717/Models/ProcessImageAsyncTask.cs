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

    public class ProcessImageAsyncTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片转码输出配置。</p>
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
        /// <p>图片美颜配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeautyConfig")]
        public ImageBeautyConfig BeautyConfig{ get; set; }

        /// <summary>
        /// <p>Ai抠图配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiCutOutConfig")]
        public AiCutOutConfig AiCutOutConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "EncodeConfig.", this.EncodeConfig);
            this.SetParamObj(map, prefix + "EnhanceConfig.", this.EnhanceConfig);
            this.SetParamObj(map, prefix + "BeautyConfig.", this.BeautyConfig);
            this.SetParamObj(map, prefix + "AiCutOutConfig.", this.AiCutOutConfig);
        }
    }
}

