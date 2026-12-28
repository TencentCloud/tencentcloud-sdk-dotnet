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

    public class DescribeClusterDefendQuotaInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待开启防护集群所属账号 AppID 列表。最多为当前账号可访问的成员账号数，重复值自动去重，不能包含 0，必须在当前账号可访问的成员范围内；不传时取 MemberId 对应的成员账号（未传 MemberId 时为当前登录账号）。可通过 DescribeClusterListV2 接口返回项中的 AppID 字段获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIDList")]
        public long?[] AppIDList{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AppIDList.", this.AppIDList);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

