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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class PathologyV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 报告类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathologicalReportType")]
        public Report PathologicalReportType{ get; set; }

        /// <summary>
        /// 描述段落
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public DescInfo Desc{ get; set; }

        /// <summary>
        /// 诊断结论
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public SummaryInfo Summary{ get; set; }

        /// <summary>
        /// 报告全文
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportText")]
        public string ReportText{ get; set; }

        /// <summary>
        /// 淋巴结总计转移信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LymphTotal")]
        public LymphTotal[] LymphTotal{ get; set; }

        /// <summary>
        /// 单淋巴结转移信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LymphNodes")]
        public LymphNode[] LymphNodes{ get; set; }

        /// <summary>
        /// ihc信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ihc")]
        public IHCV2[] Ihc{ get; set; }

        /// <summary>
        /// 临床诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Clinical")]
        public BaseInfo Clinical{ get; set; }

        /// <summary>
        /// 是否癌前病变
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Precancer")]
        public HistologyClass Precancer{ get; set; }

        /// <summary>
        /// 是否恶性肿瘤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Malignant")]
        public HistologyClass Malignant{ get; set; }

        /// <summary>
        /// 是否良性肿瘤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Benigntumor")]
        public HistologyClass Benigntumor{ get; set; }

        /// <summary>
        /// 送检材料
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleType")]
        public BaseInfo SampleType{ get; set; }

        /// <summary>
        /// 淋巴结大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LymphSize")]
        public Size[] LymphSize{ get; set; }

        /// <summary>
        /// 分子病理
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Molecular")]
        public Molecular[] Molecular{ get; set; }

        /// <summary>
        /// 数据在原PDF文件中的第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "PathologicalReportType.", this.PathologicalReportType);
            this.SetParamObj(map, prefix + "Desc.", this.Desc);
            this.SetParamObj(map, prefix + "Summary.", this.Summary);
            this.SetParamSimple(map, prefix + "ReportText", this.ReportText);
            this.SetParamArrayObj(map, prefix + "LymphTotal.", this.LymphTotal);
            this.SetParamArrayObj(map, prefix + "LymphNodes.", this.LymphNodes);
            this.SetParamArrayObj(map, prefix + "Ihc.", this.Ihc);
            this.SetParamObj(map, prefix + "Clinical.", this.Clinical);
            this.SetParamObj(map, prefix + "Precancer.", this.Precancer);
            this.SetParamObj(map, prefix + "Malignant.", this.Malignant);
            this.SetParamObj(map, prefix + "Benigntumor.", this.Benigntumor);
            this.SetParamObj(map, prefix + "SampleType.", this.SampleType);
            this.SetParamArrayObj(map, prefix + "LymphSize.", this.LymphSize);
            this.SetParamArrayObj(map, prefix + "Molecular.", this.Molecular);
            this.SetParamSimple(map, prefix + "Page", this.Page);
        }
    }
}

