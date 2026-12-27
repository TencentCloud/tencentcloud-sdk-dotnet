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

    public class ModifyDBCustomClusterAddonRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>组件名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonName")]
        public string AddonName{ get; set; }

        /// <summary>
        /// <p>启用或禁用组件功能</p><p>枚举值：</p><ul><li>true： 启用</li><li>false： 禁用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>组件配置</p><p>需要填写完整的 Json 文本，如果需要清空规则，则直接传 &quot;{}&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonConfig")]
        public string AddonConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "AddonName", this.AddonName);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "AddonConfig", this.AddonConfig);
        }
    }
}

