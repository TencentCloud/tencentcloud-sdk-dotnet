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

namespace TencentCloud.Ig.V20210518.Models
{
    using System.Collections.Generic;

    public class ReportFileInfoReq : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>报告文件链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportFileUrl")]
        public string ReportFileUrl{ get; set; }

        /// <summary>
        /// <p>报告文件类型，1:pdf，2:图片</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportFileType")]
        public long? ReportFileType{ get; set; }

        /// <summary>
        /// <p>报告id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportId")]
        public string ReportId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReportFileUrl", this.ReportFileUrl);
            this.SetParamSimple(map, prefix + "ReportFileType", this.ReportFileType);
            this.SetParamSimple(map, prefix + "ReportId", this.ReportId);
        }
    }
}

