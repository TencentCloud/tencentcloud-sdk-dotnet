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

    public class DescribeSecurityGroupBindCVMsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>安全组ID<br>参数格式：形如 sg-xxxxxxxx<br>入参限制：不能为空，且长度不超过64个字符<br>取值参考：通过资产中心的安全组资产列表获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupID")]
        public string SecurityGroupID{ get; set; }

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
            this.SetParamSimple(map, prefix + "SecurityGroupID", this.SecurityGroupID);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

