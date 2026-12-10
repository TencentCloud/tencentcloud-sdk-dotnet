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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CNAPIGwSecretKey : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>绑定数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindCount")]
        public ulong? BindCount{ get; set; }

        /// <summary>
        /// <p>是否可以绑定</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanBind")]
        public bool? CanBind{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>密钥生成方式。</p><p>枚举值：</p><ul><li>System： 系统自动生成</li><li>Custom： 用户自定义</li><li>KMS： 使用 KMS 密钥</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>JWT凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JWTCredentialConfig")]
        public AIGWJWTCredentialConfig JWTCredentialConfig{ get; set; }

        /// <summary>
        /// <p>KMS凭证名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyName")]
        public string KmsKeyName{ get; set; }

        /// <summary>
        /// <p>KMS凭证版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyVersion")]
        public string KmsKeyVersion{ get; set; }

        /// <summary>
        /// <p>修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>密钥名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>OAuth2凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OAuthCredentialConfig")]
        public AIGWOAuthCredentialConfig OAuthCredentialConfig{ get; set; }

        /// <summary>
        /// <p>OIDC凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OIDCCredentialConfig")]
        public AIGWOIDCCredentialConfig OIDCCredentialConfig{ get; set; }

        /// <summary>
        /// <p>Agent 密钥类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>密钥归属资源类型。</p><p>枚举值：</p><ul><li>Consumer： 消费者</li><li>ModelService： 模型服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>密钥id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyId")]
        public string SecretKeyId{ get; set; }

        /// <summary>
        /// <p>密钥协议类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretType")]
        public string SecretType{ get; set; }

        /// <summary>
        /// <p>密钥明文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretValue")]
        public string SecretValue{ get; set; }

        /// <summary>
        /// <p>状态。</p><p>枚举值：</p><ul><li>Enable： 启用</li><li>Disable： 禁用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>同步状态</p><p>枚举值：</p><ul><li>Fail： 失败</li><li>Success： 成功</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// <p>资源类型</p><p>枚举值：</p><ul><li>Public： 公共</li><li>Private： 私有</li><li>SourceDeleted： 资源删除</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>同步版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncedVersion")]
        public string SyncedVersion{ get; set; }

        /// <summary>
        /// <p>AK/SK凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AKSKCredentialConfig")]
        public AIGWAKSKCredentialConfig AKSKCredentialConfig{ get; set; }

        /// <summary>
        /// <p>CAM凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CAMCredentialConfig")]
        public AIGWCAMCredentialConfig CAMCredentialConfig{ get; set; }

        /// <summary>
        /// <p>Bearer Token凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BearerTokenCredentialConfig")]
        public AIGWBearerTokenCredentialConfig BearerTokenCredentialConfig{ get; set; }

        /// <summary>
        /// <p>Basic Auth凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicCredentialConfig")]
        public AIGWBasicCredentialConfig BasicCredentialConfig{ get; set; }

        /// <summary>
        /// <p>自定义Header凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHeaderCredentialConfig")]
        public AIGWCustomHeaderCredentialConfig CustomHeaderCredentialConfig{ get; set; }

        /// <summary>
        /// <p>自定义Query参数凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryParamCredentialConfig")]
        public AIGWQueryParamCredentialConfig QueryParamCredentialConfig{ get; set; }

        /// <summary>
        /// <p>该消费者密钥绑定的模型密钥列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoundModelSecretKeys")]
        public AIGWSimpleSecretKey[] BoundModelSecretKeys{ get; set; }

        /// <summary>
        /// <p>绑定了该模型密钥的消费者密钥列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoundConsumerSecretKeys")]
        public AIGWSimpleSecretKey[] BoundConsumerSecretKeys{ get; set; }

        /// <summary>
        /// <p>可选返回字段，仅 IncludeCreationInfo=true 且 ResourceType=Consumer 时存在。凭证内容生成方式：System 自动生成、Custom 自定义、KMS。旧 GenerateType=AutoWithConsumer 映射为 System；其他值保持原 GenerateType，未知值由前端显示“未知”。不改写原 GenerateType。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialGenerateType")]
        public string CredentialGenerateType{ get; set; }

        /// <summary>
        /// <p>可选返回字段，仅 IncludeCreationInfo=true 且 ResourceType=Consumer 时存在。创建来源：Manual 手动新建、AutoWithConsumer 随消费者自动新建、Batch 批量新建。按持久化 BatchId 和原 GenerateType 判定，不按名称前缀猜测。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationSource")]
        public string CreationSource{ get; set; }

        /// <summary>
        /// <p>可选返回字段，仅 IncludeCreationInfo=true 且 ResourceType=Consumer 时存在。批量创建填原批次 ID，非批量为空字符串。来源关联随密钥保留，不因批次结果过期而消失；此字段不表示批次结果或明文仍可读取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchId")]
        public string BatchId{ get; set; }

        /// <summary>
        /// <p>最后一个有效整数秒，UTC RFC3339；其后一秒起到期。永久或不适用时为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>到期日，按 ExpireTimeZone 返回 YYYY-MM-DD；永久或不适用时为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireDate")]
        public string ExpireDate{ get; set; }

        /// <summary>
        /// <p>到期时间的 IANA 时区，如 Asia/Shanghai；永久或不适用时为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTimeZone")]
        public string ExpireTimeZone{ get; set; }

        /// <summary>
        /// <p>到期前提醒天数，降序排列；无提醒、永久或不适用时为空数组。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReminderDays")]
        public long?[] ReminderDays{ get; set; }

        /// <summary>
        /// <p>有效期乐观锁版本，修改时作为 ExpectedExpireVersion 传回；不适用时为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireVersion")]
        public long? ExpireVersion{ get; set; }

        /// <summary>
        /// <p>有效期状态：NotApplicable、Permanent、Valid、ExpiringSoon、Expired；ExpiringSoon 表示剩余有效期不超过 7 天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationStatus")]
        public string ExpirationStatus{ get; set; }

        /// <summary>
        /// <p>有效期配置同步状态：NotApplicable、Pending、CPApplied、Failed。CPApplied 表示控制面应用完成，不代表全部数据面已确认。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationSyncStatus")]
        public string ExpirationSyncStatus{ get; set; }

        /// <summary>
        /// <p>禁用原因：空字符串、Manual、Expired、Unknown。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableReason")]
        public string DisableReason{ get; set; }

        /// <summary>
        /// <p>恢复启用时间，UTC RFC3339；无记录或不适用时为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecoveryTime")]
        public string RecoveryTime{ get; set; }

        /// <summary>
        /// <p>是否允许通过专用查看接口读取 API Key 明文；综合密钥状态、到期状态与当前调用方权限判断。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanRevealSecretValue")]
        public bool? CanRevealSecretValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindCount", this.BindCount);
            this.SetParamSimple(map, prefix + "CanBind", this.CanBind);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamObj(map, prefix + "JWTCredentialConfig.", this.JWTCredentialConfig);
            this.SetParamSimple(map, prefix + "KmsKeyName", this.KmsKeyName);
            this.SetParamSimple(map, prefix + "KmsKeyVersion", this.KmsKeyVersion);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "OAuthCredentialConfig.", this.OAuthCredentialConfig);
            this.SetParamObj(map, prefix + "OIDCCredentialConfig.", this.OIDCCredentialConfig);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "SecretKeyId", this.SecretKeyId);
            this.SetParamSimple(map, prefix + "SecretType", this.SecretType);
            this.SetParamSimple(map, prefix + "SecretValue", this.SecretValue);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "SyncedVersion", this.SyncedVersion);
            this.SetParamObj(map, prefix + "AKSKCredentialConfig.", this.AKSKCredentialConfig);
            this.SetParamObj(map, prefix + "CAMCredentialConfig.", this.CAMCredentialConfig);
            this.SetParamObj(map, prefix + "BearerTokenCredentialConfig.", this.BearerTokenCredentialConfig);
            this.SetParamObj(map, prefix + "BasicCredentialConfig.", this.BasicCredentialConfig);
            this.SetParamObj(map, prefix + "CustomHeaderCredentialConfig.", this.CustomHeaderCredentialConfig);
            this.SetParamObj(map, prefix + "QueryParamCredentialConfig.", this.QueryParamCredentialConfig);
            this.SetParamArrayObj(map, prefix + "BoundModelSecretKeys.", this.BoundModelSecretKeys);
            this.SetParamArrayObj(map, prefix + "BoundConsumerSecretKeys.", this.BoundConsumerSecretKeys);
            this.SetParamSimple(map, prefix + "CredentialGenerateType", this.CredentialGenerateType);
            this.SetParamSimple(map, prefix + "CreationSource", this.CreationSource);
            this.SetParamSimple(map, prefix + "BatchId", this.BatchId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "ExpireDate", this.ExpireDate);
            this.SetParamSimple(map, prefix + "ExpireTimeZone", this.ExpireTimeZone);
            this.SetParamArraySimple(map, prefix + "ReminderDays.", this.ReminderDays);
            this.SetParamSimple(map, prefix + "ExpireVersion", this.ExpireVersion);
            this.SetParamSimple(map, prefix + "ExpirationStatus", this.ExpirationStatus);
            this.SetParamSimple(map, prefix + "ExpirationSyncStatus", this.ExpirationSyncStatus);
            this.SetParamSimple(map, prefix + "DisableReason", this.DisableReason);
            this.SetParamSimple(map, prefix + "RecoveryTime", this.RecoveryTime);
            this.SetParamSimple(map, prefix + "CanRevealSecretValue", this.CanRevealSecretValue);
        }
    }
}

