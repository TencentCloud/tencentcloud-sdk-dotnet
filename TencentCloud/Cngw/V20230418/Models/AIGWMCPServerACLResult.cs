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

    public class AIGWMCPServerACLResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>黑白名单鉴权类型</p><p>枚举值：</p><ul><li>None： 不鉴权</li><li>Allow： 白名单</li><li>Deny： 黑名单</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLType")]
        public string ACLType{ get; set; }

        /// <summary>
        /// <p>关联的消费者ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumers")]
        public AIGWACLSubject[] ACLConsumers{ get; set; }

        /// <summary>
        /// <p>关联的消费者组ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumerGroups")]
        public AIGWACLSubject[] ACLConsumerGroups{ get; set; }

        /// <summary>
        /// <p>认证类型</p><p>枚举值：</p><ul><li>None： 无认证</li><li>ApiKey： API Key认证</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public string AuthType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ACLType", this.ACLType);
            this.SetParamArrayObj(map, prefix + "ACLConsumers.", this.ACLConsumers);
            this.SetParamArrayObj(map, prefix + "ACLConsumerGroups.", this.ACLConsumerGroups);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
        }
    }
}

