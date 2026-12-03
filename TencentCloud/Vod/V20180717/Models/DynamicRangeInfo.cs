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

namespace TencentCloud.Vod.V20180717.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class DynamicRangeInfo : AbstractModel
    {
        
        /// <summary>
        /// <p>画面动态范围信息。</p><p>枚举值：</p><ul><li>SDR： Standard Dynamic Range 标准动态范围</li><li>HDR： High Dynamic Range 高动态范围</li><li>Unknown： 无法判定视频的动态范围，例如未探测到可识别的 HDR/SDR 属性或探测失败</li></ul>
        /// </summary>
        [JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>高动态范围类型，当 Type 为 HDR 时有效。目前支持的可取值：</p><li>hdr10：表示 hdr10 标准；</li><li>hlg：表示 hlg 标准。</li>
        /// </summary>
        [JsonProperty("HDRType")]
        public string HDRType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "HDRType", this.HDRType);
        }
    }
}

