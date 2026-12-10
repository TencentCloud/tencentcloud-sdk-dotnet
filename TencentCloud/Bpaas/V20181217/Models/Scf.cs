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

namespace TencentCloud.Bpaas.V20181217.Models
{
    using System.Collections.Generic;

    public class Scf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Scf函数地域id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfRegion")]
        public string ScfRegion{ get; set; }

        /// <summary>
        /// Scf函数地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfRegionName")]
        public string ScfRegionName{ get; set; }

        /// <summary>
        /// Scf函数名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfName")]
        public string ScfName{ get; set; }

        /// <summary>
        /// Scf函数入参
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Params")]
        public ScfParam[] Params{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScfRegion", this.ScfRegion);
            this.SetParamSimple(map, prefix + "ScfRegionName", this.ScfRegionName);
            this.SetParamSimple(map, prefix + "ScfName", this.ScfName);
            this.SetParamArrayObj(map, prefix + "Params.", this.Params);
        }
    }
}

