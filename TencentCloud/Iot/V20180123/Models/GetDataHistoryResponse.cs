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

namespace TencentCloud.Iot.V20180123.Models
{
    using System.Collections.Generic;

    public class GetDataHistoryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据历史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataHistory")]
        public DataHistoryEntry[] DataHistory{ get; set; }

        /// <summary>
        /// 查询游标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScrollId")]
        public string ScrollId{ get; set; }

        /// <summary>
        /// 查询游标超时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScrollTimeout")]
        public ulong? ScrollTimeout{ get; set; }

        /// <summary>
        /// 唯一请求 ID，每次请求都会返回。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "DataHistory.", this.DataHistory);
            this.SetParamSimple(map, prefix + "ScrollId", this.ScrollId);
            this.SetParamSimple(map, prefix + "ScrollTimeout", this.ScrollTimeout);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

