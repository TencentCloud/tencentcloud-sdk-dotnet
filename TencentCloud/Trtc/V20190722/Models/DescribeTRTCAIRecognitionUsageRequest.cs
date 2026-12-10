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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class DescribeTRTCAIRecognitionUsageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 查询开始时间，格式为YYYY-MM-DD HH:mm:ss。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 查询结束时间，格式为YYYY-MM-DD HH:mm:ss。单次查询统计区间最多不能超过31天。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 用量类型列表。
        /// - conversation AI 实时对话
        /// - asr 语音转文本
        /// - translation 实时翻译
        /// - tts 实时语音合成
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuType")]
        public string[] AuType{ get; set; }

        /// <summary>
        /// 应用ID，可不传。传应用ID时返回的是该应用的用量，不传时返回多个应用的合计值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public string SdkAppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "AuType.", this.AuType);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
        }
    }
}

