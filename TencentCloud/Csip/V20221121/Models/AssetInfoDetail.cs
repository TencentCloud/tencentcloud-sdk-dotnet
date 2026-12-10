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

    public class AssetInfoDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public string AppID{ get; set; }

        /// <summary>
        /// CVE编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVEId")]
        public string CVEId{ get; set; }

        /// <summary>
        /// 是扫描，0默认未扫描，1正在扫描，2扫描完成，3扫描出错
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsScan")]
        public long? IsScan{ get; set; }

        /// <summary>
        /// 影响资产数目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InfluenceAsset")]
        public long? InfluenceAsset{ get; set; }

        /// <summary>
        /// 未修复资产数目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotRepairAsset")]
        public long? NotRepairAsset{ get; set; }

        /// <summary>
        /// 未防护资产数目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotProtectAsset")]
        public long? NotProtectAsset{ get; set; }

        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 任务百分比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPercent")]
        public long? TaskPercent{ get; set; }

        /// <summary>
        /// 任务时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTime")]
        public long? TaskTime{ get; set; }

        /// <summary>
        /// 扫描时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTime")]
        public string ScanTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "CVEId", this.CVEId);
            this.SetParamSimple(map, prefix + "IsScan", this.IsScan);
            this.SetParamSimple(map, prefix + "InfluenceAsset", this.InfluenceAsset);
            this.SetParamSimple(map, prefix + "NotRepairAsset", this.NotRepairAsset);
            this.SetParamSimple(map, prefix + "NotProtectAsset", this.NotProtectAsset);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskPercent", this.TaskPercent);
            this.SetParamSimple(map, prefix + "TaskTime", this.TaskTime);
            this.SetParamSimple(map, prefix + "ScanTime", this.ScanTime);
        }
    }
}

