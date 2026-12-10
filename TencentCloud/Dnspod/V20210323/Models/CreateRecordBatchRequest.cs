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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class CreateRecordBatchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>域名ID，多个域名ID用英文逗号进行分割。可以通过接口DescribeDomainList查到所有的Domain以及DomainId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainIdList")]
        public string[] DomainIdList{ get; set; }

        /// <summary>
        /// <p>记录数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordList")]
        public AddRecordBatch[] RecordList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DomainIdList.", this.DomainIdList);
            this.SetParamArrayObj(map, prefix + "RecordList.", this.RecordList);
        }
    }
}

