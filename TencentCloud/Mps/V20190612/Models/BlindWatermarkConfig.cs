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

    public class BlindWatermarkConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 增加盲水印
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddBlindWatermark")]
        public AddBlindWatermarkConfig AddBlindWatermark{ get; set; }

        /// <summary>
        /// 提取盲水印
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtractBlindWatermark")]
        public ExtractBlindWatermarkConfig ExtractBlindWatermark{ get; set; }

        /// <summary>
        /// 移除盲水印
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveBlindWatermark")]
        public RemoveBlindWatermarkConfig RemoveBlindWatermark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "AddBlindWatermark.", this.AddBlindWatermark);
            this.SetParamObj(map, prefix + "ExtractBlindWatermark.", this.ExtractBlindWatermark);
            this.SetParamObj(map, prefix + "RemoveBlindWatermark.", this.RemoveBlindWatermark);
        }
    }
}

