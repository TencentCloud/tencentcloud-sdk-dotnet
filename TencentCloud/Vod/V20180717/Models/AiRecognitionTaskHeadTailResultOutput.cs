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
    using System.Collections.Generic;

    public class AiRecognitionTaskHeadTailResultOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 片头识别置信度。取值：0~100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadConfidence")]
        public float? HeadConfidence{ get; set; }

        /// <summary>
        /// 视频片头的结束时间点，单位：秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadTimeOffset")]
        public float? HeadTimeOffset{ get; set; }

        /// <summary>
        /// 片尾识别置信度。取值：0~100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TailConfidence")]
        public float? TailConfidence{ get; set; }

        /// <summary>
        /// 视频片尾的开始时间点，单位：秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TailTimeOffset")]
        public float? TailTimeOffset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HeadConfidence", this.HeadConfidence);
            this.SetParamSimple(map, prefix + "HeadTimeOffset", this.HeadTimeOffset);
            this.SetParamSimple(map, prefix + "TailConfidence", this.TailConfidence);
            this.SetParamSimple(map, prefix + "TailTimeOffset", this.TailTimeOffset);
        }
    }
}

