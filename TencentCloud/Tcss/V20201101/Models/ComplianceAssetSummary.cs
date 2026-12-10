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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ComplianceAssetSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产类别。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// 是否为客户的首次检测。与CheckStatus配合使用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCustomerFirstCheck")]
        public bool? IsCustomerFirstCheck{ get; set; }

        /// <summary>
        /// 检测状态
        /// 
        /// CHECK_UNINIT, 用户未启用此功能
        /// 
        /// CHECK_INIT, 待检测
        /// 
        /// CHECK_RUNNING, 检测中
        /// 
        /// CHECK_FINISHED, 检测完成
        /// 
        /// CHECK_FAILED, 检测失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckStatus")]
        public string CheckStatus{ get; set; }

        /// <summary>
        /// 此类别的检测进度，为 0~100 的数。若未在检测中，无此字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckProgress")]
        public float? CheckProgress{ get; set; }

        /// <summary>
        /// 此类资产通过的检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassedPolicyItemCount")]
        public ulong? PassedPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产未通过的检测的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedPolicyItemCount")]
        public ulong? FailedPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产下未通过的严重级别的检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedCriticalPolicyItemCount")]
        public ulong? FailedCriticalPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产下未通过的高危检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedHighRiskPolicyItemCount")]
        public ulong? FailedHighRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产下未通过的中危检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedMediumRiskPolicyItemCount")]
        public ulong? FailedMediumRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产下未通过的低危检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedLowRiskPolicyItemCount")]
        public ulong? FailedLowRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// 此类资产下提示级别的检测项的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticePolicyItemCount")]
        public ulong? NoticePolicyItemCount{ get; set; }

        /// <summary>
        /// 通过检测的资产的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassedAssetCount")]
        public ulong? PassedAssetCount{ get; set; }

        /// <summary>
        /// 未通过检测的资产的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedAssetCount")]
        public ulong? FailedAssetCount{ get; set; }

        /// <summary>
        /// 此类资产的合规率，0~100的数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetPassedRate")]
        public float? AssetPassedRate{ get; set; }

        /// <summary>
        /// 检测失败的资产的数目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanFailedAssetCount")]
        public ulong? ScanFailedAssetCount{ get; set; }

        /// <summary>
        /// 上次检测的耗时，单位为秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckCostTime")]
        public float? CheckCostTime{ get; set; }

        /// <summary>
        /// 上次检测的时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCheckTime")]
        public string LastCheckTime{ get; set; }

        /// <summary>
        /// 定时检测规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodRule")]
        public CompliancePeriodTaskRule PeriodRule{ get; set; }

        /// <summary>
        /// 已开启的检查项总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenPolicyItemCount")]
        public ulong? OpenPolicyItemCount{ get; set; }

        /// <summary>
        /// 已忽略的检查项总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoredPolicyItemCount")]
        public ulong? IgnoredPolicyItemCount{ get; set; }

        /// <summary>
        /// 总检测项数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPolicyItemCount")]
        public ulong? TotalPolicyItemCount{ get; set; }

        /// <summary>
        /// 检测主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectHostCount")]
        public ulong? DetectHostCount{ get; set; }

        /// <summary>
        /// 当前任务剩余时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftTime")]
        public ulong? LeftTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "IsCustomerFirstCheck", this.IsCustomerFirstCheck);
            this.SetParamSimple(map, prefix + "CheckStatus", this.CheckStatus);
            this.SetParamSimple(map, prefix + "CheckProgress", this.CheckProgress);
            this.SetParamSimple(map, prefix + "PassedPolicyItemCount", this.PassedPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedPolicyItemCount", this.FailedPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedCriticalPolicyItemCount", this.FailedCriticalPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedHighRiskPolicyItemCount", this.FailedHighRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedMediumRiskPolicyItemCount", this.FailedMediumRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedLowRiskPolicyItemCount", this.FailedLowRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "NoticePolicyItemCount", this.NoticePolicyItemCount);
            this.SetParamSimple(map, prefix + "PassedAssetCount", this.PassedAssetCount);
            this.SetParamSimple(map, prefix + "FailedAssetCount", this.FailedAssetCount);
            this.SetParamSimple(map, prefix + "AssetPassedRate", this.AssetPassedRate);
            this.SetParamSimple(map, prefix + "ScanFailedAssetCount", this.ScanFailedAssetCount);
            this.SetParamSimple(map, prefix + "CheckCostTime", this.CheckCostTime);
            this.SetParamSimple(map, prefix + "LastCheckTime", this.LastCheckTime);
            this.SetParamObj(map, prefix + "PeriodRule.", this.PeriodRule);
            this.SetParamSimple(map, prefix + "OpenPolicyItemCount", this.OpenPolicyItemCount);
            this.SetParamSimple(map, prefix + "IgnoredPolicyItemCount", this.IgnoredPolicyItemCount);
            this.SetParamSimple(map, prefix + "TotalPolicyItemCount", this.TotalPolicyItemCount);
            this.SetParamSimple(map, prefix + "DetectHostCount", this.DetectHostCount);
            this.SetParamSimple(map, prefix + "LeftTime", this.LeftTime);
        }
    }
}

