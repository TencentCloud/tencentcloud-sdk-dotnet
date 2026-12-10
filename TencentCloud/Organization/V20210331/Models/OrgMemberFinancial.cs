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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class OrgMemberFinancial : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 成员Uin。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberUin")]
        public long? MemberUin{ get; set; }

        /// <summary>
        /// 成员名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberName")]
        public string MemberName{ get; set; }

        /// <summary>
        /// 消耗金额，单位：元。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public float? TotalCost{ get; set; }

        /// <summary>
        /// 占比%。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ratio")]
        public string Ratio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MemberUin", this.MemberUin);
            this.SetParamSimple(map, prefix + "MemberName", this.MemberName);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "Ratio", this.Ratio);
        }
    }
}

