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

    public class DescribeAccessKeyAlarmRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 过滤器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }

        /// <summary>
        /// 集团账号的成员id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// 访问密钥的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyID")]
        public ulong? AccessKeyID{ get; set; }

        /// <summary>
        /// 源IP的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPID")]
        public ulong? SourceIPID{ get; set; }

        /// <summary>
        /// 账号uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "AccessKeyID", this.AccessKeyID);
            this.SetParamSimple(map, prefix + "SourceIPID", this.SourceIPID);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
        }
    }
}

