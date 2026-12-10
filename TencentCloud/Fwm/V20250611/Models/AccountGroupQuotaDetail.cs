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

    public class AccountGroupQuotaDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 账号组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// 账号组成员数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberCount")]
        public long? MemberCount{ get; set; }

        /// <summary>
        /// 取组内 RemainQuota 最小成员的值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainQuota")]
        public long? RemainQuota{ get; set; }

        /// <summary>
        /// 同上成员的 TotalQuota
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalQuota")]
        public long? TotalQuota{ get; set; }

        /// <summary>
        /// 同上成员的 DispatchRuleNum
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DispatchRuleNum")]
        public long? DispatchRuleNum{ get; set; }

        /// <summary>
        /// 同上成员的 OriginRuleNum
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginRuleNum")]
        public long? OriginRuleNum{ get; set; }

        /// <summary>
        /// 配额最少的成员 Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BottleneckUin")]
        public string BottleneckUin{ get; set; }

        /// <summary>
        /// 成员列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Members")]
        public Account[] Members{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "MemberCount", this.MemberCount);
            this.SetParamSimple(map, prefix + "RemainQuota", this.RemainQuota);
            this.SetParamSimple(map, prefix + "TotalQuota", this.TotalQuota);
            this.SetParamSimple(map, prefix + "DispatchRuleNum", this.DispatchRuleNum);
            this.SetParamSimple(map, prefix + "OriginRuleNum", this.OriginRuleNum);
            this.SetParamSimple(map, prefix + "BottleneckUin", this.BottleneckUin);
            this.SetParamArrayObj(map, prefix + "Members.", this.Members);
        }
    }
}

