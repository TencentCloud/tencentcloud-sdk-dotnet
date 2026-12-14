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

    public class SandboxHostStat : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱模块名</p><p>枚举值：</p><ul><li>ACL：访问控制</li><li>DLP：数据防泄漏</li><li>LLM_AUDIT：LLM 审计</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>该模块规则在本主机的生效状态</p><p>枚举值：</p><ul><li>ON：有已开启规则覆盖该主机</li><li>OFF：无已开启规则覆盖该主机</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>覆盖该主机的主机规则数（未删除，含已关闭）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCount")]
        public long? RuleCount{ get; set; }

        /// <summary>
        /// <p>该主机的未处理告警数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCount")]
        public long? AlertCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RuleCount", this.RuleCount);
            this.SetParamSimple(map, prefix + "AlertCount", this.AlertCount);
        }
    }
}

