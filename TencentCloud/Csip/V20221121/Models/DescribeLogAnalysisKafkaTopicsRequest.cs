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

    public class DescribeLogAnalysisKafkaTopicsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CKafka 实例所在地域 ID，例如 ap-guangzhou。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public string RegionId{ get; set; }

        /// <summary>
        /// <p>待查询 Topic 的 CKafka 实例 ID，例如 ckafka-7ghz3q2m。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instance")]
        public string Instance{ get; set; }

        /// <summary>
        /// <p>CKafka 资源所属账号的 UIN。当前账号调用时必须与登录账号 UIN 一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CkafkaUin")]
        public string CkafkaUin{ get; set; }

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
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "Instance", this.Instance);
            this.SetParamSimple(map, prefix + "CkafkaUin", this.CkafkaUin);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

