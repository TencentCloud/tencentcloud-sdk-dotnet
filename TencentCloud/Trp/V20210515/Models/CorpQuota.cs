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

namespace TencentCloud.Trp.V20210515.Models
{
    using System.Collections.Generic;

    public class CorpQuota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpId")]
        public ulong? CorpId{ get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpName")]
        public string CorpName{ get; set; }

        /// <summary>
        /// 额度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quota")]
        public Quota Quota{ get; set; }

        /// <summary>
        /// 额度使用量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageQuota")]
        public UsageQuota UsageQuota{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CorpId", this.CorpId);
            this.SetParamSimple(map, prefix + "CorpName", this.CorpName);
            this.SetParamObj(map, prefix + "Quota.", this.Quota);
            this.SetParamObj(map, prefix + "UsageQuota.", this.UsageQuota);
        }
    }
}

