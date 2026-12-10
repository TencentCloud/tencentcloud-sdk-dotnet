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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class SwitchClusterZoneRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>当前可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldZone")]
        public string OldZone{ get; set; }

        /// <summary>
        /// <p>要切换到的可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewZone")]
        public string NewZone{ get; set; }

        /// <summary>
        /// <p>维护期间执行-yes,立即执行-no</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInMaintainPeriod")]
        public string IsInMaintainPeriod{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "OldZone", this.OldZone);
            this.SetParamSimple(map, prefix + "NewZone", this.NewZone);
            this.SetParamSimple(map, prefix + "IsInMaintainPeriod", this.IsInMaintainPeriod);
        }
    }
}

