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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeSkillSecScanResultResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>总体检测结论。</p><p>枚举值：</p><ul><li>0：未知</li><li>1：命中违规</li><li>2：无违规</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultCode")]
        public long? ResultCode{ get; set; }

        /// <summary>
        /// <p>废弃，请使用AppSecResult字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public SkillScanQueryData Data{ get; set; }

        /// <summary>
        /// <p>应用安全检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppSecResult")]
        public SkillAppSecResult AppSecResult{ get; set; }

        /// <summary>
        /// <p>内容安全检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentSecResult")]
        public SkillContentSecResult ContentSecResult{ get; set; }

        /// <summary>
        /// <p>链接推广检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LinkSecResult")]
        public SkillLinkSecResult[] LinkSecResult{ get; set; }

        /// <summary>
        /// <p>病毒识别检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusDetectionResult")]
        public SkillVirusDetectionResult[] VirusDetectionResult{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResultCode", this.ResultCode);
            this.SetParamObj(map, prefix + "Data.", this.Data);
            this.SetParamObj(map, prefix + "AppSecResult.", this.AppSecResult);
            this.SetParamObj(map, prefix + "ContentSecResult.", this.ContentSecResult);
            this.SetParamArrayObj(map, prefix + "LinkSecResult.", this.LinkSecResult);
            this.SetParamArrayObj(map, prefix + "VirusDetectionResult.", this.VirusDetectionResult);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

