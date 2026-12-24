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

    public class RiskCenterScanPlanItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 扫描计划ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public ulong? ID{ get; set; }

        /// <summary>
        /// 计划创建者appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAppID")]
        public ulong? CreateAppID{ get; set; }

        /// <summary>
        /// 扫描计划名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanName")]
        public string ScanPlanName{ get; set; }

        /// <summary>
        /// 扫描计划表达式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanContent")]
        public string ScanPlanContent{ get; set; }

        /// <summary>
        ///  扫描模块(1:网络扫描;2:agentless扫描)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanModule")]
        public ulong? ScanModule{ get; set; }

        /// <summary>
        /// 扫描项目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanItem")]
        public string ScanItem{ get; set; }

        /// <summary>
        /// 扫描资产类型(0:全部资产;1:剔除资产;2:自选资产;3:核心资产)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanAssetType")]
        public ulong? ScanAssetType{ get; set; }

        /// <summary>
        /// 扫描指定账号数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIDCount")]
        public ulong? TargetAppIDCount{ get; set; }

        /// <summary>
        /// 扫描资产数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public ulong? AssetCount{ get; set; }

        /// <summary>
        /// 剔除资产数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeAssetCount")]
        public ulong? ExcludeAssetCount{ get; set; }

        /// <summary>
        /// 扫描计划开启状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanStatus")]
        public string ScanPlanStatus{ get; set; }

        /// <summary>
        /// 计划已执行任务数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCount")]
        public ulong? TaskCount{ get; set; }

        /// <summary>
        /// 时区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanTimezone")]
        public string ScanPlanTimezone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "CreateAppID", this.CreateAppID);
            this.SetParamSimple(map, prefix + "ScanPlanName", this.ScanPlanName);
            this.SetParamSimple(map, prefix + "ScanPlanContent", this.ScanPlanContent);
            this.SetParamSimple(map, prefix + "ScanModule", this.ScanModule);
            this.SetParamSimple(map, prefix + "ScanItem", this.ScanItem);
            this.SetParamSimple(map, prefix + "ScanAssetType", this.ScanAssetType);
            this.SetParamSimple(map, prefix + "TargetAppIDCount", this.TargetAppIDCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "ExcludeAssetCount", this.ExcludeAssetCount);
            this.SetParamSimple(map, prefix + "ScanPlanStatus", this.ScanPlanStatus);
            this.SetParamSimple(map, prefix + "TaskCount", this.TaskCount);
            this.SetParamSimple(map, prefix + "ScanPlanTimezone", this.ScanPlanTimezone);
        }
    }
}

