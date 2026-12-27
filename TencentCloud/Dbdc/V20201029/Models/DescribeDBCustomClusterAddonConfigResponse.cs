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

namespace TencentCloud.Dbdc.V20201029.Models
{
    using System.Collections.Generic;

    public class DescribeDBCustomClusterAddonConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>组件名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonName")]
        public string AddonName{ get; set; }

        /// <summary>
        /// <p>组件配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonConfig")]
        public string AddonConfig{ get; set; }

        /// <summary>
        /// <p>组件版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>组件启用状态</p><p>枚举值：</p><ul><li>true： 已启用</li><li>false： 未启用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>配置下发状态</p><p>枚举值：</p><ul><li>true： 已下发</li><li>false： 下发中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Applied")]
        public bool? Applied{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddonName", this.AddonName);
            this.SetParamSimple(map, prefix + "AddonConfig", this.AddonConfig);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Applied", this.Applied);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

