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

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class KTVMusicDefinitionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规格，取值有：
        /// <li>audio/mi：低规格；</li>
        /// <li>audio/lo：中规格；</li>
        /// <li>audio/hi：高规格。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public string Definition{ get; set; }

        /// <summary>
        /// 码率，单位为 bps。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public long? Bitrate{ get; set; }

        /// <summary>
        /// 文件大小，单位为字节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public long? Size{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
            this.SetParamSimple(map, prefix + "Size", this.Size);
        }
    }
}

