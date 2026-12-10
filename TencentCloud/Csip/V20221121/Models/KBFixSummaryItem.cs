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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class KBFixSummaryItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// KB补丁ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KBId")]
        public long? KBId{ get; set; }

        /// <summary>
        /// KB补丁名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KBName")]
        public string KBName{ get; set; }

        /// <summary>
        /// KB编号（如 KB5001234）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KBNo")]
        public string KBNo{ get; set; }

        /// <summary>
        /// 关联漏洞数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedVulCount")]
        public long? RelatedVulCount{ get; set; }

        /// <summary>
        /// 受影响主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedCount")]
        public long? AffectedCount{ get; set; }

        /// <summary>
        /// 修复后是否需要重启系统
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public bool? NeedReboot{ get; set; }

        /// <summary>
        /// 前置依赖补丁（逗号分隔的KB编号列表）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KBPreCondition")]
        public string KBPreCondition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KBId", this.KBId);
            this.SetParamSimple(map, prefix + "KBName", this.KBName);
            this.SetParamSimple(map, prefix + "KBNo", this.KBNo);
            this.SetParamSimple(map, prefix + "RelatedVulCount", this.RelatedVulCount);
            this.SetParamSimple(map, prefix + "AffectedCount", this.AffectedCount);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
            this.SetParamSimple(map, prefix + "KBPreCondition", this.KBPreCondition);
        }
    }
}

