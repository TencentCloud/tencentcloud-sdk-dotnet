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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeReleaseFileSignRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 超时时间，不填默认是 5 分钟
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// bucket类型，不填默认1:web，2:app
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public long? FileType{ get; set; }

        /// <summary>
        /// 获取临时签名的bucket是境内还是境外（1表示境外，其它表示境内）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Site")]
        public long? Site{ get; set; }

        /// <summary>
        /// ProjectID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "Site", this.Site);
            this.SetParamSimple(map, prefix + "ID", this.ID);
        }
    }
}

