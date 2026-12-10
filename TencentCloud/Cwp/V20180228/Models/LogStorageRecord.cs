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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class LogStorageRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 年月份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Month")]
        public string Month{ get; set; }

        /// <summary>
        /// 存储量，字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedSize")]
        public ulong? UsedSize{ get; set; }

        /// <summary>
        /// 总量，字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireSize")]
        public ulong? InquireSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Month", this.Month);
            this.SetParamSimple(map, prefix + "UsedSize", this.UsedSize);
            this.SetParamSimple(map, prefix + "InquireSize", this.InquireSize);
        }
    }
}

