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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWMCPToolVersion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>创建者</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// <p>是否生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActive")]
        public bool? IsActive{ get; set; }

        /// <summary>
        /// <p>总参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalParam")]
        public ulong? TotalParam{ get; set; }

        /// <summary>
        /// <p>版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "IsActive", this.IsActive);
            this.SetParamSimple(map, prefix + "TotalParam", this.TotalParam);
            this.SetParamSimple(map, prefix + "Version", this.Version);
        }
    }
}

