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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class BatchAttachAssetTagRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 打标成功的资产数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessCount")]
        public long? SuccessCount{ get; set; }

        /// <summary>
        /// 打标失败的资产数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCount")]
        public long? FailureCount{ get; set; }

        /// <summary>
        /// 各资产打标详细结果，与入参 Items 顺序一一对应
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Results")]
        public AttachAssetTagResult[] Results{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SuccessCount", this.SuccessCount);
            this.SetParamSimple(map, prefix + "FailureCount", this.FailureCount);
            this.SetParamArrayObj(map, prefix + "Results.", this.Results);
        }
    }
}

