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

    public class MediaCastProjectInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 输入源列表。输入源列表最大个数为100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInfos")]
        public MediaCastSourceInfo[] SourceInfos{ get; set; }

        /// <summary>
        /// 输出源列表。输出源列表最大个数为10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationInfos")]
        public MediaCastDestinationInfo[] DestinationInfos{ get; set; }

        /// <summary>
        /// 输出媒体配置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMediaSetting")]
        public MediaCastOutputMediaSetting OutputMediaSetting{ get; set; }

        /// <summary>
        /// 播放控制参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaySetting")]
        public MediaCastPlaySetting PlaySetting{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "SourceInfos.", this.SourceInfos);
            this.SetParamArrayObj(map, prefix + "DestinationInfos.", this.DestinationInfos);
            this.SetParamObj(map, prefix + "OutputMediaSetting.", this.OutputMediaSetting);
            this.SetParamObj(map, prefix + "PlaySetting.", this.PlaySetting);
        }
    }
}

