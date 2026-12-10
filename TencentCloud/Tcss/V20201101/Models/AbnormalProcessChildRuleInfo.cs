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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class AbnormalProcessChildRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>进程路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessPath")]
        public string ProcessPath{ get; set; }

        /// <summary>
        /// <p>策略模式，   RULE_MODE_RELEASE: 放行<br>   RULE_MODE_ALERT: 告警<br>   RULE_MODE_HOLDUP:拦截</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleMode")]
        public string RuleMode{ get; set; }

        /// <summary>
        /// <p>命令行参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdLine")]
        public string CmdLine{ get; set; }

        /// <summary>
        /// <p>子策略id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>威胁等级，HIGH:高，MIDDLE:中，LOW:低</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleLevel")]
        public string RuleLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProcessPath", this.ProcessPath);
            this.SetParamSimple(map, prefix + "RuleMode", this.RuleMode);
            this.SetParamSimple(map, prefix + "CmdLine", this.CmdLine);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleLevel", this.RuleLevel);
        }
    }
}

