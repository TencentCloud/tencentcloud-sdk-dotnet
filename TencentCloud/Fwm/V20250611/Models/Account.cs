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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class Account : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>租户appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>租户uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>剩余可用额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainQuota")]
        public long? RemainQuota{ get; set; }

        /// <summary>
        /// <p>租户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// <p>下发规则数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DispatchRuleNum")]
        public long? DispatchRuleNum{ get; set; }

        /// <summary>
        /// <p>产品已有规则数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginRuleNum")]
        public long? OriginRuleNum{ get; set; }

        /// <summary>
        /// <p>总额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalQuota")]
        public long? TotalQuota{ get; set; }

        /// <summary>
        /// <p>成员Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// <p>成员信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Member")]
        public MemberInfo Member{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "RemainQuota", this.RemainQuota);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "DispatchRuleNum", this.DispatchRuleNum);
            this.SetParamSimple(map, prefix + "OriginRuleNum", this.OriginRuleNum);
            this.SetParamSimple(map, prefix + "TotalQuota", this.TotalQuota);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamObj(map, prefix + "Member.", this.Member);
        }
    }
}

