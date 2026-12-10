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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class SwitcherPgmOutputConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 导播台输出模板 ID，可取值：
        /// <li>10001：分辨率为1080 P；</li>
        /// <li>10002：分辨率为720 P；</li>
        /// <li>10003：分辨率为480 P。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// 导播台输出宽，单位：像素。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// 导播台输出高，单位：像素。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// 导播台输出帧率，单位：帧/秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public ulong? Fps{ get; set; }

        /// <summary>
        /// 导播台输出码率， 单位：bit/s。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitRate")]
        public ulong? BitRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "BitRate", this.BitRate);
        }
    }
}

