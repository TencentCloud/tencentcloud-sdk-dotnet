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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class RecordTimeLine : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>时间片段开始时间，UTC秒数，例如：1662114146</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Begin")]
        public ulong? Begin{ get; set; }

        /// <summary>
        /// <p>时间片段结束时间，UTC秒数，例如：1662114146</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("End")]
        public ulong? End{ get; set; }

        /// <summary>
        /// <p>对应时间片段的hls播放url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsUrl")]
        public string HlsUrl{ get; set; }

        /// <summary>
        /// <p>对应时间片段的flv播放url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlvUrl")]
        public string FlvUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Begin", this.Begin);
            this.SetParamSimple(map, prefix + "End", this.End);
            this.SetParamSimple(map, prefix + "HlsUrl", this.HlsUrl);
            this.SetParamSimple(map, prefix + "FlvUrl", this.FlvUrl);
        }
    }
}

