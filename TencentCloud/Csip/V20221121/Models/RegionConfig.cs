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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RegionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>地域</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>地域中文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// <p>是否境外</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Foreign")]
        public long? Foreign{ get; set; }

        /// <summary>
        /// <p>地域码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// <p>是否自驾云</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoDriveCloud")]
        public long? IsAutoDriveCloud{ get; set; }

        /// <summary>
        /// <p>是否支持nat</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportNat")]
        public long? IsSupportNat{ get; set; }

        /// <summary>
        /// <p>地区信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionArea")]
        public string RegionArea{ get; set; }

        /// <summary>
        /// <p>地域英文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionNameEN")]
        public string RegionNameEN{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "Foreign", this.Foreign);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "IsAutoDriveCloud", this.IsAutoDriveCloud);
            this.SetParamSimple(map, prefix + "IsSupportNat", this.IsSupportNat);
            this.SetParamSimple(map, prefix + "RegionArea", this.RegionArea);
            this.SetParamSimple(map, prefix + "RegionNameEN", this.RegionNameEN);
        }
    }
}

