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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class DescribeDBInstancesAttributeResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>定期备份状态 enable-开启，disable-关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegularBackupEnable")]
        public string RegularBackupEnable{ get; set; }

        /// <summary>
        /// <p>定期备份保留天数 [90 - 3650]天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegularBackupSaveDays")]
        public ulong? RegularBackupSaveDays{ get; set; }

        /// <summary>
        /// <p>定期备份策略 years-每年，quarters-每季度，months-每月</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegularBackupStrategy")]
        public string RegularBackupStrategy{ get; set; }

        /// <summary>
        /// <p>定期备份保留个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegularBackupCounts")]
        public ulong? RegularBackupCounts{ get; set; }

        /// <summary>
        /// <p>定期备份开始日期，格式-YYYY-MM-DD 默认当前日期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegularBackupStartTime")]
        public string RegularBackupStartTime{ get; set; }

        /// <summary>
        /// <p>阻塞进程阈值，单位毫秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockedThreshold")]
        public long? BlockedThreshold{ get; set; }

        /// <summary>
        /// <p>慢SQL、阻塞、死锁扩展事件文件保留时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventSaveDays")]
        public long? EventSaveDays{ get; set; }

        /// <summary>
        /// <p>TDE透明数据加密配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TDEConfig")]
        public TDEConfigAttribute TDEConfig{ get; set; }

        /// <summary>
        /// <p>SSL加密</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLConfig")]
        public SSLConfig SSLConfig{ get; set; }

        /// <summary>
        /// <p>双节点备机只读信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrReadableInfo")]
        public DrReadableInfo DrReadableInfo{ get; set; }

        /// <summary>
        /// <p>等待回收的IP列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldVipList")]
        public OldVip[] OldVipList{ get; set; }

        /// <summary>
        /// <p>操作日志采集状态，enable-采集中，disable-不可用，renew_doing-配置开启或关闭中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XEventStatus")]
        public string XEventStatus{ get; set; }

        /// <summary>
        /// <p>多节点备机只读信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiDrReadableInfo")]
        public DrReadableInfo[] MultiDrReadableInfo{ get; set; }

        /// <summary>
        /// <p>是否开启磁盘加密，1-开启，0-未开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDiskEncryptFlag")]
        public long? IsDiskEncryptFlag{ get; set; }

        /// <summary>
        /// <p>是否安全限制部分功能，0-没有限制，1-有限制。限制的功能有：修改可用区、迁移变配、DTS数据迁移等</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSafetyLimited")]
        public ulong? IsSafetyLimited{ get; set; }

        /// <summary>
        /// <p>是否支持创建SA权限账号，0-不支持，1-支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportSA")]
        public ulong? IsSupportSA{ get; set; }

        /// <summary>
        /// <p>慢SQL阈值，单位毫秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowLogThreshold")]
        public long? SlowLogThreshold{ get; set; }

        /// <summary>
        /// <p>密码复杂度增强状态</p><p>枚举值：</p><ul><li>0： 未开启</li><li>1： 开启中</li><li>2： 已开启</li><li>3： 开启失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordPolicyStatus")]
        public long? PasswordPolicyStatus{ get; set; }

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
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "RegularBackupEnable", this.RegularBackupEnable);
            this.SetParamSimple(map, prefix + "RegularBackupSaveDays", this.RegularBackupSaveDays);
            this.SetParamSimple(map, prefix + "RegularBackupStrategy", this.RegularBackupStrategy);
            this.SetParamSimple(map, prefix + "RegularBackupCounts", this.RegularBackupCounts);
            this.SetParamSimple(map, prefix + "RegularBackupStartTime", this.RegularBackupStartTime);
            this.SetParamSimple(map, prefix + "BlockedThreshold", this.BlockedThreshold);
            this.SetParamSimple(map, prefix + "EventSaveDays", this.EventSaveDays);
            this.SetParamObj(map, prefix + "TDEConfig.", this.TDEConfig);
            this.SetParamObj(map, prefix + "SSLConfig.", this.SSLConfig);
            this.SetParamObj(map, prefix + "DrReadableInfo.", this.DrReadableInfo);
            this.SetParamArrayObj(map, prefix + "OldVipList.", this.OldVipList);
            this.SetParamSimple(map, prefix + "XEventStatus", this.XEventStatus);
            this.SetParamArrayObj(map, prefix + "MultiDrReadableInfo.", this.MultiDrReadableInfo);
            this.SetParamSimple(map, prefix + "IsDiskEncryptFlag", this.IsDiskEncryptFlag);
            this.SetParamSimple(map, prefix + "IsSafetyLimited", this.IsSafetyLimited);
            this.SetParamSimple(map, prefix + "IsSupportSA", this.IsSupportSA);
            this.SetParamSimple(map, prefix + "SlowLogThreshold", this.SlowLogThreshold);
            this.SetParamSimple(map, prefix + "PasswordPolicyStatus", this.PasswordPolicyStatus);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

