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

namespace TencentCloud.Bma.V20210624.Models
{
    using System.Collections.Generic;

    public class Monitor : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 作品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkId")]
        public long? WorkId{ get; set; }

        /// <summary>
        /// 作品名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkName")]
        public string WorkName{ get; set; }

        /// <summary>
        /// 作品内容类型 01-视频 02-音频 03-文本 04-图片
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkType")]
        public string WorkType{ get; set; }

        /// <summary>
        /// 侵权平台数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortPlatNum")]
        public long? TortPlatNum{ get; set; }

        /// <summary>
        /// 侵权链接数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortURLNum")]
        public long? TortURLNum{ get; set; }

        /// <summary>
        /// 监测时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorTime")]
        public string MonitorTime{ get; set; }

        /// <summary>
        /// 0-待监测 1-监测中 2-不监测 3-暂停监测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorStatus")]
        public long? MonitorStatus{ get; set; }

        /// <summary>
        /// 作品类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkCategory")]
        public string WorkCategory{ get; set; }

        /// <summary>
        /// 新增时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertTime")]
        public string InsertTime{ get; set; }

        /// <summary>
        /// 监测状态说明
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorNote")]
        public string MonitorNote{ get; set; }

        /// <summary>
        /// 作品类型全部展示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkCategoryAll")]
        public string WorkCategoryAll{ get; set; }

        /// <summary>
        /// 存证状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceStatus")]
        public long? EvidenceStatus{ get; set; }

        /// <summary>
        /// 存证状态说明
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceNote")]
        public string EvidenceNote{ get; set; }

        /// <summary>
        /// 侵权站点数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortSiteNum")]
        public long? TortSiteNum{ get; set; }

        /// <summary>
        /// 监测截止时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorEndTime")]
        public string MonitorEndTime{ get; set; }

        /// <summary>
        /// 是否自动续费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenew")]
        public long? AutoRenew{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkId", this.WorkId);
            this.SetParamSimple(map, prefix + "WorkName", this.WorkName);
            this.SetParamSimple(map, prefix + "WorkType", this.WorkType);
            this.SetParamSimple(map, prefix + "TortPlatNum", this.TortPlatNum);
            this.SetParamSimple(map, prefix + "TortURLNum", this.TortURLNum);
            this.SetParamSimple(map, prefix + "MonitorTime", this.MonitorTime);
            this.SetParamSimple(map, prefix + "MonitorStatus", this.MonitorStatus);
            this.SetParamSimple(map, prefix + "WorkCategory", this.WorkCategory);
            this.SetParamSimple(map, prefix + "InsertTime", this.InsertTime);
            this.SetParamSimple(map, prefix + "MonitorNote", this.MonitorNote);
            this.SetParamSimple(map, prefix + "WorkCategoryAll", this.WorkCategoryAll);
            this.SetParamSimple(map, prefix + "EvidenceStatus", this.EvidenceStatus);
            this.SetParamSimple(map, prefix + "EvidenceNote", this.EvidenceNote);
            this.SetParamSimple(map, prefix + "TortSiteNum", this.TortSiteNum);
            this.SetParamSimple(map, prefix + "MonitorEndTime", this.MonitorEndTime);
            this.SetParamSimple(map, prefix + "AutoRenew", this.AutoRenew);
        }
    }
}

