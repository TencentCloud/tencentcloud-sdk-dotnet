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

    public class OperateRiskRulePolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 启用或者禁用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateType")]
        public string OperateType{ get; set; }

        /// <summary>
        /// 风险规则ID集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleIDs")]
        public string[] RuleIDs{ get; set; }

        /// <summary>
        /// 是否选择全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAll")]
        public bool? CheckAll{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// 用户AppID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAppID")]
        public ulong? UserAppID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OperateType", this.OperateType);
            this.SetParamArraySimple(map, prefix + "RuleIDs.", this.RuleIDs);
            this.SetParamSimple(map, prefix + "CheckAll", this.CheckAll);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "UserAppID", this.UserAppID);
        }
    }
}

