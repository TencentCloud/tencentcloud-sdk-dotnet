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

namespace TencentCloud.Drm.V20181115.Models
{
    using System.Collections.Generic;

    public class PlaybackPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>播放许可证的有效期</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseDurationSeconds")]
        public ulong? LicenseDurationSeconds{ get; set; }

        /// <summary>
        /// <p>开始播放后，允许最长播放时间</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaybackDurationSeconds")]
        public ulong? PlaybackDurationSeconds{ get; set; }

        /// <summary>
        /// <p>是否允许下发离线license</p><p>默认值：false</p><p>widevine方案，<br>当CanPersistent为true时，根据license request中请求的是online还是offline license自动匹配下发。<br>当CanPersistent为false时，只下发online license。</p><p>fairplay方案。<br>当CanPersistent为true时，只下发offline license。<br>当CanPersistent为false时，只下发online license。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanPersistent")]
        public bool? CanPersistent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseDurationSeconds", this.LicenseDurationSeconds);
            this.SetParamSimple(map, prefix + "PlaybackDurationSeconds", this.PlaybackDurationSeconds);
            this.SetParamSimple(map, prefix + "CanPersistent", this.CanPersistent);
        }
    }
}

