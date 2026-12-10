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

namespace TencentCloud.Essbasic.V20201222.Models
{
    using System.Collections.Generic;

    public class DescribeFaceIdResultsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调用方信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Caller")]
        public Caller Caller{ get; set; }

        /// <summary>
        /// 慧眼业务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WbAppId")]
        public string WbAppId{ get; set; }

        /// <summary>
        /// 订单号(orderNo); 限制在3个或以内
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderNumbers")]
        public string[] OrderNumbers{ get; set; }

        /// <summary>
        /// 1:视频+照片,2:照片,3:视频,0（或其他数字）:无; 可选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public long? FileType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Caller.", this.Caller);
            this.SetParamSimple(map, prefix + "WbAppId", this.WbAppId);
            this.SetParamArraySimple(map, prefix + "OrderNumbers.", this.OrderNumbers);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
        }
    }
}

