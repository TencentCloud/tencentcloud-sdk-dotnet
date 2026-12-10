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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class AclConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 开关，取值有：
        /// <li> on：开启；</li>
        /// <li> off：关闭。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// 用户自定义规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclUserRules")]
        public AclUserRule[] AclUserRules{ get; set; }

        /// <summary>
        /// 托管定制规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Customizes")]
        public AclUserRule[] Customizes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamArrayObj(map, prefix + "AclUserRules.", this.AclUserRules);
            this.SetParamArrayObj(map, prefix + "Customizes.", this.Customizes);
        }
    }
}

