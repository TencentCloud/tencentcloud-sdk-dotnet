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

    public class ModifyAliasDomainStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 站点 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// 别称域名状态，取值有：
        /// <li> false：开启别称域名；</li>
        /// <li> true：关闭别称域名。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paused")]
        public bool? Paused{ get; set; }

        /// <summary>
        /// 待修改状态的别称域名名称。如果为空，则不执行修改状态操作。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasNames")]
        public string[] AliasNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Paused", this.Paused);
            this.SetParamArraySimple(map, prefix + "AliasNames.", this.AliasNames);
        }
    }
}

